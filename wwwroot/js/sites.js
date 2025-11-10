// wwwroot/js/sites.js
document.addEventListener('DOMContentLoaded', () => {
    loadSites();
    setupModal();
});

let allSites = [];

async function loadSites() {
    try {
        const res = await fetch('/Website/GetAllWebsite');
        if (!res.ok) throw new Error('خطا در دریافت سایت‌ها');
        const json = await res.json();
        allSites = json.data || [];
        renderTable();
    } catch (err) {
        console.error('خطا:', err);
        document.getElementById('sitesTableBody').innerHTML =
            '<tr><td colspan="6" class="loading-text">خطا در بارگذاری</td></tr>';
    }
}

function renderTable() {
    const tbody = document.getElementById('sitesTableBody');
    tbody.innerHTML = '';
    if (allSites.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="loading-text">سایتی یافت نشد</td></tr>';
        return;
    }

    allSites.forEach(site => {
        const lastChecked = site.lastChecked ? toShamsiDateTime(site.lastChecked) : '—';
        const interval = site.checkIntervalMinutes || 5;
        const statusText = site.isActive ? 'فعال' : 'غیرفعال';
        const statusClass = site.isActive ? 'status-active' : 'status-inactive';

        const row = document.createElement('tr');
        row.innerHTML = `
            <td><strong>${escapeHtml(site.name)}</strong></td>
            <td>
                <a href="${site.url}" target="_blank" class="url-link">
                    ${escapeHtml(site.url)}
                </a>
            </td>
            <td>${interval} دقیقه</td>
            <td>${lastChecked}</td>
            <td><span class="status-badge ${statusClass}">${statusText}</span></td>
            <td>
                <div class="action-buttons">
                    <button class="btn btn-sm btn-primary" onclick="openEditModal(${site.id})">
                        ویرایش
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="deleteSite(${site.id})">
                        حذف
                    </button>
                </div>
            </td>
        `;
        tbody.appendChild(row);
    });
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function toShamsiDateTime(utcString) {
    if (!utcString) return '—';
    const date = new Date(utcString);
    if (isNaN(date)) return '—';
    return new Intl.DateTimeFormat('fa-IR-u-nu-latn', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
    }).format(date).replace(/\u200E/g, '').replace(/\u061C/g, '');
}

function setupModal() {
    const modal = document.getElementById('siteModal');
    const addBtn = document.getElementById('addSiteBtn');
    const closeBtns = document.querySelectorAll('.close');

    addBtn.onclick = () => openModal();
    closeBtns.forEach(btn => btn.onclick = () => modal.classList.remove('active'));
    window.onclick = e => { if (e.target === modal) modal.classList.remove('active'); };

    document.getElementById('siteForm').onsubmit = async e => {
        e.preventDefault();
        const id = document.getElementById('siteId').value;
        const payload = {
            name: document.getElementById('siteName').value.trim(),
            url: document.getElementById('siteUrl').value.trim(),
            checkIntervalMinutes: parseInt(document.getElementById('checkInterval').value) || 5,
            isActive: document.getElementById('isActive').checked
        };

        try {
            const url = id ? '/Website/UpdateWebsite' : '/Website/CreateWebsite';
            const method = id ? 'PUT' : 'POST';
            const body = id ? { ...payload, id: parseInt(id) } : payload;

            const res = await fetch(url, {
                method,
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body)
            });

            const result = await res.json();
            if (res.ok) {
                modal.classList.remove('active');
                document.getElementById('siteForm').reset();
                loadSites();
            } else {
                alert(result.message || 'خطا در ذخیره');
            }
        } catch (err) {
            alert('خطا در ارتباط با سرور');
        }
    };
}

function openModal(site = null) {
    document.getElementById('modalTitle').textContent = site ? 'ویرایش سایت' : 'افزودن سایت';
    document.getElementById('siteId').value = site?.id || '';
    document.getElementById('siteName').value = site?.name || '';
    document.getElementById('siteUrl').value = site?.url || '';
    document.getElementById('checkInterval').value = site?.checkIntervalMinutes || 5;
    document.getElementById('isActive').checked = site?.isActive ?? true;
    document.getElementById('siteModal').classList.add('active');
}

function openEditModal(id) {
    const site = allSites.find(s => s.id === id);
    if (site) openModal(site);
}

async function deleteSite(id) {
    if (!confirm('مطمئنید می‌خواهید این سایت را حذف کنید؟ (غیرفعال می‌شود)')) return;
    try {
        const res = await fetch(`/Website/RemoveWebsite?id=${id}`, { method: 'DELETE' });
        const result = await res.json();
        if (res.ok) {
            loadSites();
        } else {
            alert(result.message || 'خطا در حذف');
        }
    } catch (err) {
        alert('خطا در ارتباط با سرور');
    }
}