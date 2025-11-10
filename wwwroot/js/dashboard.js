document.addEventListener('DOMContentLoaded', async () => {
    await loadSummaryFromExistingApis();
    await loadUptimeChart();
    await loadHighErrorSites();
});

async function loadSummaryFromExistingApis() {
    try {
        const sitesRes = await fetch('/Website/GetAllWebsite');
        if (!sitesRes.ok) throw new Error('خطا در دریافت سایت‌ها');
        const sitesResponse = await sitesRes.json();
        const sites = sitesResponse.data;

        const totalSites = sites.length;
        const activeSites = sites.filter(s => s.isActive).length;

        const todayShamsi = getTodayShamsiString();
        const resultsRes = await fetch(`/Report/GetResults?fromShamsi=${todayShamsi}`);
        if (!resultsRes.ok) {
            const errorText = await resultsRes.text();
            throw new Error(`خطا در دریافت نتایج: ${resultsRes.status} - ${errorText}`);
        }
        const resultsResponse = await resultsRes.json();
        const todayResults = resultsResponse.data;
        const checksToday = todayResults.length;

        const uptimePromises = sites
            .filter(s => s.isActive)
            .map(async site => {
                try {
                    const res = await fetch(`/Report/GetUptime?websiteId=${site.id}&days=7`);
                    if (!res.ok) return 0;
                    const data = await res.json();
                    return parseFloat(data.data.uptimePercentage) || 0;
                } catch {
                    return 0;
                }
            });

        const uptimes = await Promise.all(uptimePromises);
        const avgUptime = uptimes.length > 0
            ? (uptimes.reduce((a, b) => a + b, 0) / uptimes.length).toFixed(1)
            : 0;

        const cards = document.querySelectorAll('.stat-card');
        cards[0].querySelector('.value').textContent = totalSites;
        cards[1].querySelector('.value').textContent = activeSites;
        cards[2].querySelector('.value').textContent = checksToday;
        cards[3].querySelector('.value').textContent = avgUptime + '%';

        cards.forEach(card => card.classList.remove('loading'));
    } catch (err) {
        console.error('خطا در بارگذاری خلاصه:', err);
        document.querySelectorAll('.stat-card .value').forEach(v => v.textContent = '—');
    }
}

function getTodayShamsiString() {
    const persianDate = new Intl.DateTimeFormat('fa-IR-u-nu-latn', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit'
    }).format(new Date());
    return persianDate.replace(/\u200E/g, '').replace(/\u061C/g, '');
}

async function loadUptimeChart() {
    try {
        const today = new Date();
        const sevenDaysAgo = new Date(today);
        sevenDaysAgo.setDate(today.getDate() - 7);

        const fromShamsi = toShamsiDateOnly(sevenDaysAgo.toISOString());

        const res = await fetch(`/Report/GetResults?fromShamsi=${fromShamsi}`);
        if (!res.ok) throw new Error('خطا در دریافت نتایج');
        const response = await res.json();
        const results = response.data;

        const daily = {};
        results.forEach(r => {
            const date = r.checkedAtShamsi.split(' ')[0];
            if (!daily[date]) daily[date] = { total: 0, success: 0 };
            daily[date].total++;
            if (r.status === 'Success') daily[date].success++;
        });

        const labels = Object.keys(daily).sort();
        const data = labels.map(date => {
            const uptime = (daily[date].success / daily[date].total * 100).toFixed(1);
            return uptime;
        });

        new Chart(document.getElementById('uptimeChart'), {
            type: 'line',
            data: {
                labels,
                datasets: [{
                    label: 'آپتایم (%)',
                    data,
                    borderColor: '#3498db',
                    backgroundColor: 'rgba(52, 152, 219, 0.1)',
                    fill: true,
                    tension: 0.4
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { display: false },
                    tooltip: { callbacks: { label: ctx => `${ctx.parsed.y}%` } }
                },
                scales: {
                    y: {
                        min: 0,
                        max: 100,
                        ticks: { callback: v => v + '%' }
                    }
                }
            }
        });
    } catch (err) {
        console.error('خطا در نمودار:', err);
        document.querySelector('.chart-container').innerHTML =
            '<p class="loading-text">خطا در بارگذاری نمودار</p>';
    }
}
async function loadHighErrorSites() {
    try {
        const res = await fetch('/Report/GetHighErrorWebsites?days=7&minErrors=3');
        if (!res.ok) throw new Error('خطا در دریافت سایت‌های پرخطا');
        const response = await res.json();
        const sites = response.data;

        const container = document.getElementById('errorSitesList');
        container.innerHTML = '';

        if (!sites || sites.length === 0) {
            container.innerHTML = '<p class="loading-text">هیچ سایت پرخطایی یافت نشد</p>';
            return;
        }

        sites.forEach(s => {
            const div = document.createElement('div');
            div.className = 'error-item';
            div.innerHTML = `
                <div>
                    <strong>${s.websiteName}</strong>
                    <small>(${s.errorCount} خطا)</small>
                </div>
                <small>${toShamsiDateOnly(s.lastError)}: آخرین خطا</small>
            `;
            container.appendChild(div);
        });
    } catch (err) {
        console.error('خطا در سایت‌های پرخطا:', err);
        document.getElementById('errorSitesList').innerHTML = '<p class="loading-text">خطا در بارگذاری</p>';
    }
}

function toShamsiDateOnly(utcString) {
    const date = new Date(utcString);
    const persian = new Intl.DateTimeFormat('fa-IR-u-nu-latn', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit'
    }).format(date);
    return persian.replace(/\u200E/g, '').replace(/\u061C/g, '');
}