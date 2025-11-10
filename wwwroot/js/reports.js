// wwwroot/js/reports.js
document.addEventListener('DOMContentLoaded', () => {
    loadSitesForFilter();
    setupFilterEvents();
});

let allSites = [];

async function loadSitesForFilter() {
    try {
        const res = await fetch('/Website/GetAllWebsite');
        if (!res.ok) throw new Error('خطا در دریافت سایت‌ها');
        const json = await res.json();
        allSites = json.data || [];

        const select = document.getElementById('filterSite');
        select.innerHTML = '<option value="">همه سایت‌ها</option>';
        allSites.forEach(site => {
            const opt = document.createElement('option');
            opt.value = site.id;
            opt.textContent = site.name;
            select.appendChild(opt);
        });
    } catch (err) {
        console.error('خطا:', err);
    }
}

function setupFilterEvents() {
    document.getElementById('applyFilter').onclick = applyFilter;
    document.getElementById('clearFilter').onclick = clearFilter;
    document.getElementById('fromShamsi').addEventListener('input', autoApply);
    document.getElementById('toShamsi').addEventListener('input', autoApply);
    document.getElementById('filterSite').addEventListener('change', autoApply);
    document.getElementById('filterStatus').addEventListener('change', autoApply);
}

function autoApply() {
    clearTimeout(window.filterTimeout);
    window.filterTimeout = setTimeout(applyFilter, 600);
}

async function applyFilter() {
    const websiteId = document.getElementById('filterSite').value;
    const fromShamsi = document.getElementById('fromShamsi').value.trim();
    const toShamsi = document.getElementById('toShamsi').value.trim();
    const status = document.getElementById('filterStatus').value;

    const params = new URLSearchParams();
    if (websiteId) params.append('websiteId', websiteId);
    if (fromShamsi) params.append('fromShamsi', fromShamsi);
    if (toShamsi) params.append('toShamsi', toShamsi);
    if (status) params.append('status', status);

    const url = `/Report/GetResults?${params.toString()}`;
    const tbody = document.getElementById('resultsBody');

    try {
        tbody.innerHTML = '<tr><td colspan="5" class="loading-text">در حال بارگذاری...</td></tr>';
        const res = await fetch(url);
        if (!res.ok) throw new Error('خطا در دریافت نتایج');
        const json = await res.json();
        const results = json.data || [];

        if (results.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="loading-text">نتیجه‌ای یافت نشد</td></tr>';
            return;
        }

        tbody.innerHTML = '';
        results.forEach(r => {
            // رفع باگ: استفاده از WebsiteName به جای websiteId
            const siteName = r.websiteName || 'نامشخص';

            const row = document.createElement('tr');
            row.innerHTML = `
                <td><strong>${escapeHtml(siteName)}</strong></td>
                <td>${escapeHtml(r.checkedAtShamsi)}</td>
                <td><span class="status-badge status-${r.status.toLowerCase()}">${getStatusText(r.status)}</span></td>
                <td>${r.responseTimeMs || '—'}</td>
                <td>${r.httpStatusCode || '—'}</td>
            `;
            tbody.appendChild(row);
        });
    } catch (err) {
        console.error('خطا:', err);
        tbody.innerHTML = '<tr><td colspan="5" class="loading-text">خطا در بارگذاری</td></tr>';
    }
}

function clearFilter() {
    document.getElementById('filterSite').value = '';
    document.getElementById('fromShamsi').value = '';
    document.getElementById('toShamsi').value = '';
    document.getElementById('filterStatus').value = '';
    document.getElementById('resultsBody').innerHTML = '<tr><td colspan="5" class="loading-text">لطفاً فیلتر را اعمال کنید</td></tr>';
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function getStatusText(status) {
    const map = {
        'Success': 'موفق',
        'HttpError': 'خطای HTTP',
        'Timeout': 'تایم‌اوت',
        'DnsError': 'خطای DNS',
        'Error': 'خطای عمومی'
    };
    return map[status] || status;
}