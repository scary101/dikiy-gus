(function () {
    const instances = {};

    async function ensureChartLoaded() {
        if (window.Chart) return;

        const scriptId = 'chartjs-cdn-script';
        if (document.getElementById(scriptId)) {
            // Уже грузится — ждём
            await new Promise((resolve, reject) => {
                const el = document.getElementById(scriptId);
                el.addEventListener('load', resolve);
                el.addEventListener('error', reject);
            });
            return;
        }

        await new Promise((resolve, reject) => {
            const s = document.createElement('script');
            s.id = scriptId;
            s.src = 'https://cdn.jsdelivr.net/npm/chart.js@4.4.1/dist/chart.umd.min.js';
            s.crossOrigin = 'anonymous';
            s.referrerPolicy = 'no-referrer';
            s.onload = resolve;
            s.onerror = () => {
                console.warn('⚠️ Не удалось загрузить Chart.js с CDN, пробуем локальную копию...');
                // fallback на локальную версию
                const local = document.createElement('script');
                local.src = '/static/js/chart.umd.min.js';
                local.onload = resolve;
                local.onerror = reject;
                document.head.appendChild(local);
            };
            document.head.appendChild(s);
        });
    }

    function ensureJsPdfLoaded() {
        if (window.jspdf && window.jspdf.jsPDF) return Promise.resolve();
        return new Promise((resolve, reject) => {
            if (document.getElementById('jspdf-cdn-script')) {
                const existing = document.getElementById('jspdf-cdn-script');
                existing.addEventListener('load', () => resolve());
                existing.addEventListener('error', reject);
                return;
            }
            const s = document.createElement('script');
            s.id = 'jspdf-cdn-script';
            s.src = 'https://cdn.jsdelivr.net/npm/jspdf@2.5.1/dist/jspdf.umd.min.js';
            s.crossOrigin = 'anonymous';
            s.referrerPolicy = 'no-referrer';
            s.onload = () => resolve();
            s.onerror = reject;
            document.head.appendChild(s);
        });
    }

    function getOrCreate(id, ctx, config) {
        if (instances[id]) {
            instances[id].destroy();
        }
        instances[id] = new Chart(ctx, config);
        return instances[id];
    }

    window.walletChart = {
        render: async function (canvasId, labels, data) {
            await ensureChartLoaded();

            const canvas = document.getElementById(canvasId);
            if (!canvas) {
                return;
            }
            const ctx = canvas.getContext('2d');
            const gradient = ctx.createLinearGradient(0, 0, 0, 200);
            gradient.addColorStop(0, 'rgba(13,110,253,0.25)');
            gradient.addColorStop(1, 'rgba(13,110,253,0.00)');

            const cfg = {
                type: 'line',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Выплаты',
                        data: data,
                        borderColor: 'rgba(13,110,253,1)',
                        backgroundColor: gradient,
                        borderWidth: 2,
                        pointRadius: 3,
                        tension: 0.3,
                        fill: true
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: {
                            grid: { display: false },
                            ticks: {
                                color: getComputedStyle(document.documentElement).getPropertyValue('--text-color') || '#333'
                            }
                        },
                        y: {
                            grid: { 
                                color: getComputedStyle(document.documentElement).getPropertyValue('--border-color') || 'rgba(0,0,0,0.05)'
                            },
                            ticks: {
                                color: getComputedStyle(document.documentElement).getPropertyValue('--text-color') || '#333',
                                callback: function (value) {
                                    return new Intl.NumberFormat('ru-RU').format(value) + ' ₽';
                                }
                            }
                        }
                    },
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            backgroundColor: getComputedStyle(document.documentElement).getPropertyValue('--card-bg') || '#fff',
                            titleColor: getComputedStyle(document.documentElement).getPropertyValue('--text-primary') || '#333',
                            bodyColor: getComputedStyle(document.documentElement).getPropertyValue('--text-color') || '#333',
                            borderColor: getComputedStyle(document.documentElement).getPropertyValue('--border-color') || '#ddd',
                            borderWidth: 1,
                            callbacks: {
                                label: function (ctx) {
                                    const v = ctx.parsed.y ?? 0;
                                    return ' ' + new Intl.NumberFormat('ru-RU', { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(v) + ' ₽';
                                }
                            }
                        }
                    }
                }
            };

            getOrCreate(canvasId, ctx, cfg);
        },

        exportTransactionsCsv: function (transactions, filename) {
            try {
                const headers = ['OrderId', 'Amount', 'Commission', 'Payout', 'Date'];
                const sep = ';';
                const lines = [headers.join(sep)];
                (transactions || []).forEach(t => {
                    const date = t.createdAt || t.date || '';
                    const row = [
                        t.orderId,
                        (t.amount ?? 0).toString().replace('.', ','),
                        (t.commission ?? 0).toString().replace('.', ','),
                        (t.payout ?? 0).toString().replace('.', ','),
                        date ? new Date(date).toISOString().slice(0, 10) : ''
                    ];
                    lines.push(row.join(sep));
                });
                const csv = lines.join('\n');
                window.downloadFile(filename || 'transactions.csv', new TextEncoder().encode(csv), 'text/csv;charset=utf-8');
            } catch (e) {
                console.error('CSV export failed', e);
            }
        },

        exportChartPdf: async function (canvasId, filename, title) {
            await ensureJsPdfLoaded();
            const canvas = document.getElementById(canvasId);
            if (!canvas) { return; }
            // Compose an offscreen canvas with title (to support Cyrillic without custom PDF fonts)
            const titleText = (title || '').toString();
            const titlePadding = 20;
            const titleHeight = titleText ? 40 : 0;
            const composed = document.createElement('canvas');
            // Match source canvas width, extend height for title
            composed.width = canvas.width;
            composed.height = canvas.height + titleHeight;
            const cctx = composed.getContext('2d');
            // Background
            cctx.fillStyle = '#ffffff';
            cctx.fillRect(0, 0, composed.width, composed.height);
            // Draw title
            if (titleText) {
                cctx.fillStyle = '#111111';
                cctx.font = 'bold 20px system-ui, -apple-system, Segoe UI, Roboto, Helvetica, Arial, sans-serif';
                cctx.textBaseline = 'top';
                // Wrap long title
                const maxWidth = composed.width - titlePadding * 2;
                const words = titleText.split(' ');
                let line = '';
                let y = titlePadding - 8;
                const lineHeight = 24;
                for (let i = 0; i < words.length; i++) {
                    const testLine = line ? line + ' ' + words[i] : words[i];
                    const metrics = cctx.measureText(testLine);
                    if (metrics.width > maxWidth && line) {
                        cctx.fillText(line, titlePadding, y);
                        line = words[i];
                        y += lineHeight;
                    } else {
                        line = testLine;
                    }
                }
                if (line) cctx.fillText(line, titlePadding, y);
            }
            // Draw chart image
            cctx.drawImage(canvas, 0, titleHeight, canvas.width, canvas.height);

            const composedImg = composed.toDataURL('image/png', 1.0);
            const { jsPDF } = window.jspdf;
            const doc = new jsPDF('p', 'mm', 'a4');
            const pageWidth = doc.internal.pageSize.getWidth();
            const pageHeight = doc.internal.pageSize.getHeight();

            const margin = 10;
            const availableWidth = pageWidth - margin * 2;
            const ratio = composed.height ? (composed.width / composed.height) : (16 / 9);
            const imgWidth = availableWidth;
            const imgHeight = imgWidth / ratio;
            const y = margin;
            doc.addImage(composedImg, 'PNG', margin, y, imgWidth, Math.min(imgHeight, pageHeight - y - margin));
            const bytes = doc.output('arraybuffer');
            window.downloadFile(filename || 'earnings.pdf', new Uint8Array(bytes), 'application/pdf');
        },

        renderRegistrationsChart: async function (canvasId, labels, data) {
            console.log("⚙️ renderRegistrationsChart called:", canvasId, labels.length, data.length);
            await ensureChartLoaded();

            const canvas = document.getElementById(canvasId);
            if (!canvas) {
                console.warn("❌ Canvas not found:", canvasId);
                return;
            }

            const ctx = canvas.getContext('2d');
            const gradient = ctx.createLinearGradient(0, 0, 0, 200);
            gradient.addColorStop(0, 'rgba(40,167,69,0.25)');
            gradient.addColorStop(1, 'rgba(40,167,69,0.00)');

            const cfg = {
                type: 'line',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Регистраций',
                        data: data,
                        borderColor: 'rgba(40,167,69,1)',
                        backgroundColor: gradient,
                        borderWidth: 2,
                        pointRadius: 4,
                        pointBackgroundColor: 'rgba(40,167,69,1)',
                        tension: 0.3,
                        fill: true
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        x: {
                            grid: { display: false },
                            ticks: {
                                color: getComputedStyle(document.documentElement).getPropertyValue('--text-color') || '#333'
                            }
                        },
                        y: {
                            beginAtZero: true,
                            ticks: {
                                color: getComputedStyle(document.documentElement).getPropertyValue('--text-color') || '#333',
                                stepSize: 1,
                                callback: function (value) {
                                    return new Intl.NumberFormat('ru-RU').format(value);
                                }
                            },
                            grid: { 
                                color: getComputedStyle(document.documentElement).getPropertyValue('--border-color') || 'rgba(0,0,0,0.05)'
                            }
                        }
                    },
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            backgroundColor: getComputedStyle(document.documentElement).getPropertyValue('--card-bg') || '#fff',
                            titleColor: getComputedStyle(document.documentElement).getPropertyValue('--text-primary') || '#333',
                            bodyColor: getComputedStyle(document.documentElement).getPropertyValue('--text-color') || '#333',
                            borderColor: getComputedStyle(document.documentElement).getPropertyValue('--border-color') || '#ddd',
                            borderWidth: 1,
                            callbacks: {
                                label: function (ctx) {
                                    const v = ctx.parsed.y ?? 0;
                                    return ' ' + new Intl.NumberFormat('ru-RU').format(v) + ' регистраций';
                                }
                            }
                        }
                    }
                }
            };

            getOrCreate(canvasId, ctx, cfg);
        }
    };
})();


