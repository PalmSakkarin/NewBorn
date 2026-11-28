(function () {
    'use strict';

    var users = [];
    var query = '';
    var currentPage = 1;
    var pageSize = 10;
    var listPage = document.getElementById('userListPage');
    var detailPage = document.getElementById('userDetailPage');
    var rowTemplate = document.getElementById('userRowTemplate');
    var emptyTemplate = document.getElementById('userEmptyTemplate');
    var detailTemplate = document.getElementById('userDetailTemplate');
    var token = document.querySelector('input[name="__RequestVerificationToken"]');

    function fullName(user) { return (user.firstName + ' ' + user.lastName).trim(); }
    function findUser(id) { return users.filter(function (user) { return user.id === id; })[0]; }

    async function request(url, options) {
        options = options || {};
        options.headers = Object.assign({ 'Content-Type': 'application/json' }, options.headers || {});
        if (token) options.headers.RequestVerificationToken = token.value;
        var response = await fetch(url, options);
        var body = null;
        try { body = await response.json(); } catch (_) { }
        if (!response.ok) throw new Error(body && body.message ? body.message : 'ดำเนินการไม่สำเร็จ');
        return body;
    }

    async function loadUsers() {
        try {
            users = await request('/Users/data?q=' + encodeURIComponent(query));
            updateList();
        } catch (error) {
            document.getElementById('uCount').textContent = error.message;
        }
    }

    function paintAvatar(container, user) {
        var image = container.querySelector('img');
        var placeholder = container.querySelector('.ico');
        image.hidden = !user.profileImage;
        placeholder.hidden = !!user.profileImage;
        if (user.profileImage) image.src = user.profileImage;
    }

    function updateList() {
        var key = query.trim().toLowerCase();
        var result = users.filter(function (user) {
            return (fullName(user) + ' ' + user.username).toLowerCase().indexOf(key) !== -1;
        });
        var pageCount = Math.max(1, Math.ceil(result.length / pageSize));
        currentPage = Math.min(currentPage, pageCount);
        var start = (currentPage - 1) * pageSize;
        var rows = document.createDocumentFragment();

        result.slice(start, start + pageSize).forEach(function (user, index) {
            var row = rowTemplate.content.firstElementChild.cloneNode(true);
            var nameLink = row.querySelector('[data-edit]');
            var status = row.querySelector('[data-status]');
            row.querySelector('[data-row-number]').textContent = String(start + index + 1);
            nameLink.textContent = fullName(user) || user.username;
            nameLink.dataset.edit = String(user.id);
            row.querySelector('[data-username]').textContent = user.username;
            status.textContent = user.isActive ? 'ใช้งาน' : 'ปิดใช้งาน';
            status.classList.add(user.isActive ? 'on' : 'off');
            row.querySelector('[data-edit].act').dataset.edit = String(user.id);
            row.querySelector('[data-delete]').dataset.delete = String(user.id);
            row.querySelector('.act[data-edit]').setAttribute('aria-label', 'แก้ไข ' + fullName(user));
            row.querySelector('[data-delete]').setAttribute('aria-label', 'ลบ ' + fullName(user));
            paintAvatar(row.querySelector('[data-avatar]'), user);
            rows.appendChild(row);
        });

        document.getElementById('uList').replaceChildren(rows);
        document.getElementById('uCount').textContent = key
            ? 'พบ ' + result.length + ' จาก ' + users.length + ' คน'
            : 'ผู้ใช้ทั้งหมด ' + users.length + ' คน';
        document.getElementById('uWrap').hidden = result.length === 0;
        document.getElementById('uEmpty').replaceChildren();
        if (result.length === 0) document.getElementById('uEmpty').appendChild(emptyTemplate.content.cloneNode(true));
        document.getElementById('pagination').hidden = result.length === 0;
        document.getElementById('pageInfo').textContent = 'หน้า ' + currentPage + ' / ' + pageCount;
        document.getElementById('previousPage').disabled = currentPage <= 1;
        document.getElementById('nextPage').disabled = currentPage >= pageCount;
    }

    function showList() {
        detailPage.hidden = true;
        detailPage.replaceChildren();
        listPage.hidden = false;
        loadUsers();
    }

    async function deleteUser(user) {
        if (!user || !window.confirm('ต้องการลบผู้ใช้ ' + fullName(user) + ' ใช่หรือไม่?')) return;
        try {
            await request('/Users/' + user.id, { method: 'DELETE' });
            await loadUsers();
        } catch (error) { window.alert(error.message); }
    }

    function renderDetail(user) {
        var draft = user
            ? { firstName: user.firstName, lastName: user.lastName, username: user.username, isActive: user.isActive, profileImage: user.profileImage }
            : { firstName: '', lastName: '', username: '', isActive: true, profileImage: null };
        detailPage.replaceChildren(detailTemplate.content.cloneNode(true));
        listPage.hidden = true;
        detailPage.hidden = false;

        var form = detailPage.querySelector('#userDetailForm');
        var firstInput = detailPage.querySelector('#firstName');
        var lastInput = detailPage.querySelector('#lastName');
        var usernameInput = detailPage.querySelector('#username');
        var passwordInput = detailPage.querySelector('#password');
        var confirmPasswordInput = detailPage.querySelector('#confirmPassword');
        var activeInput = detailPage.querySelector('#isActive');
        var photoInput = detailPage.querySelector('#photoFile');
        var photoPreview = detailPage.querySelector('.profile-img');
        var photoPlaceholder = detailPage.querySelector('.profile-placeholder');
        var deletePhotoButton = detailPage.querySelector('#deletePhoto');

        firstInput.value = draft.firstName;
        lastInput.value = draft.lastName;
        usernameInput.value = draft.username;
        activeInput.checked = draft.isActive;
        passwordInput.placeholder = user && user.hasPassword ? 'มีรหัสผ่านอยู่แล้ว' : '';
        confirmPasswordInput.placeholder = user && user.hasPassword ? 'กรอกรหัสผ่านใหม่เพื่อเปลี่ยน' : '';
        detailPage.querySelector('#passwordHint').textContent = user
            ? 'รหัสผ่านเดิมถูกเก็บแบบเข้ารหัส กรอกรหัสใหม่หากต้องการเปลี่ยน'
            : 'อย่างน้อย 6 ตัวอักษร';
        paintPhoto();
        updateActiveText();

        detailPage.querySelector('#uploadPhoto').addEventListener('click', function () { photoInput.click(); });
        photoInput.addEventListener('change', function () {
            var file = photoInput.files[0];
            var error = detailPage.querySelector('#photoError');
            if (!file) return;
            if (!/^image\/(jpeg|png|webp|gif)$/.test(file.type)) {
                error.textContent = 'ไฟล์ต้องเป็น JPG, PNG, WebP หรือ GIF'; photoInput.value = ''; return;
            }
            if (file.size > 2 * 1024 * 1024) {
                error.textContent = 'ไฟล์ใหญ่เกิน 2 MB'; photoInput.value = ''; return;
            }
            error.textContent = '';
            var reader = new FileReader();
            reader.onload = function () { draft.profileImage = reader.result; paintPhoto(); };
            reader.onerror = function () { error.textContent = 'อ่านไฟล์รูปไม่สำเร็จ กรุณาลองอีกครั้ง'; };
            reader.readAsDataURL(file);
        });
        deletePhotoButton.addEventListener('click', function () {
            draft.profileImage = null; photoInput.value = ''; detailPage.querySelector('#photoError').textContent = ''; paintPhoto();
        });
        activeInput.addEventListener('change', updateActiveText);
        detailPage.querySelector('#detailBack').addEventListener('click', showList);
        form.addEventListener('submit', async function (event) {
            event.preventDefault();
            var first = firstInput.value.trim();
            var last = lastInput.value.trim();
            var username = usernameInput.value.trim();
            var password = passwordInput.value;
            var confirmPassword = confirmPasswordInput.value;
            var usernamePattern = /^[A-Za-z0-9._-]{3,20}$/;
            var passwordError = password && password.length < 6 ? 'รหัสผ่านต้องมีอย่างน้อย 6 ตัวอักษร' : (!user && !password ? 'กรุณากรอกรหัสผ่าน' : '');
            var confirmPasswordError = password !== confirmPassword ? 'รหัสผ่านและยืนยันรหัสผ่านไม่ตรงกัน' : '';
            var usernameError = !usernamePattern.test(username) ? 'ชื่อผู้ใช้ต้องมี 3-20 ตัว ใช้ได้เฉพาะ a-z 0-9 . _ -' : '';
            detailPage.querySelector('#firstError').textContent = first ? '' : 'กรอกชื่อก่อนบันทึก';
            detailPage.querySelector('#lastError').textContent = last ? '' : 'กรอกนามสกุลก่อนบันทึก';
            detailPage.querySelector('#usernameError').textContent = usernameError;
            detailPage.querySelector('#passwordError').textContent = passwordError;
            detailPage.querySelector('#confirmPasswordError').textContent = confirmPasswordError;
            if (!first || !last || usernameError || passwordError || confirmPasswordError) return;

            var payload = { firstName: first, lastName: last, username: username, password: password || null, confirmPassword: confirmPassword || null, isActive: activeInput.checked, profileImage: draft.profileImage };
            try {
                await request(user ? '/Users/' + user.id : '/Users', { method: user ? 'PUT' : 'POST', body: JSON.stringify(payload) });
                showList();
            } catch (error) { window.alert(error.message); }
        });

        function paintPhoto() {
            photoPreview.hidden = !draft.profileImage;
            photoPlaceholder.hidden = !!draft.profileImage;
            if (draft.profileImage) photoPreview.src = draft.profileImage;
            deletePhotoButton.disabled = !draft.profileImage;
        }

        function updateActiveText() {
            detailPage.querySelector('#activeText').textContent = activeInput.checked ? 'บัญชีนี้เข้าสู่ระบบได้' : 'บัญชีนี้ถูกปิดการใช้งาน';
        }
    }

    document.getElementById('uq').addEventListener('input', function (event) { query = event.target.value; currentPage = 1; loadUsers(); });
    document.getElementById('pageSize').addEventListener('change', function (event) { pageSize = Number(event.target.value); currentPage = 1; updateList(); });
    document.getElementById('previousPage').addEventListener('click', function () { if (currentPage > 1) { currentPage--; updateList(); } });
    document.getElementById('nextPage').addEventListener('click', function () { currentPage++; updateList(); });
    document.getElementById('uAdd').addEventListener('click', function () { renderDetail(null); });
    document.getElementById('uList').addEventListener('click', function (event) {
        var edit = event.target.closest('[data-edit]');
        var remove = event.target.closest('[data-delete]');
        if (edit) { event.preventDefault(); renderDetail(findUser(Number(edit.dataset.edit))); return; }
        if (remove) { event.preventDefault(); deleteUser(findUser(Number(remove.dataset.delete))); }
    });

    loadUsers();
})();
