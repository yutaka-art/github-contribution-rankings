// UserInfo Chart Management - Compatible with Chart.js v3 (重複レンダリング防止版)
window.UserInfoChartManager = {
    contributionsChart: null,
    pieChart: null,
    isRendering: false, // レンダリング中フラグ
    
    // 初期化
    initialize: function() {
        console.log('UserInfo Chart Manager initialized');
        
        // Chart.jsの読み込みを待機
        this.waitForChartJS(() => {
            console.log('Chart.js is ready, version:', Chart.version);
        });
    },
    
    // Chart.jsの読み込みを待機
    waitForChartJS: function(callback) {
        const checkChartJS = () => {
            if (typeof Chart !== 'undefined') {
                callback();
            } else {
                console.log('Waiting for Chart.js...');
                setTimeout(checkChartJS, 100);
            }
        };
        checkChartJS();
    },
    
    // チャートレンダリング（重複防止機能付き）
    renderCharts: function(chartData, pieData) {
        // 既にレンダリング中の場合はスキップ
        if (this.isRendering) {
            console.log('Chart rendering already in progress, skipping...');
            return;
        }
        
        console.log('Starting chart rendering with data:', chartData, pieData);
        this.isRendering = true; // レンダリング開始フラグ
        
        this.waitForChartJS(() => {
            try {
                // 既存チャートの削除
                if (this.contributionsChart) {
                    this.contributionsChart.destroy();
                    this.contributionsChart = null;
                }
                if (this.pieChart) {
                    this.pieChart.destroy();
                    this.pieChart = null;
                }

                // DOM要素の確認
                const ctx1 = document.getElementById('contributionsChart');
                const ctx2 = document.getElementById('pieChart');
                
                if (!ctx1 || !ctx2) {
                    console.error('Chart canvas elements not found');
                    this.isRendering = false; // フラグをリセット
                    return;
                }

                // 棒グラフ作成 (Chart.js v3 compatible)
                this.contributionsChart = new Chart(ctx1, {
                    type: 'bar',
                    data: {
                        labels: chartData.labels || [],
                        datasets: [
                            {
                                label: 'Commits',
                                data: chartData.commits || [],
                                backgroundColor: 'rgba(102, 126, 234, 0.8)',
                                borderColor: 'rgba(102, 126, 234, 1)',
                                borderWidth: 2
                            },
                            {
                                label: 'Pull Requests',
                                data: chartData.prs || [],
                                backgroundColor: 'rgba(240, 147, 251, 0.8)',
                                borderColor: 'rgba(240, 147, 251, 1)',
                                borderWidth: 2
                            },
                            {
                                label: 'Reviews',
                                data: chartData.reviews || [],
                                backgroundColor: 'rgba(79, 172, 254, 0.8)',
                                borderColor: 'rgba(79, 172, 254, 1)',
                                borderWidth: 2
                            }
                        ]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'top',
                                labels: {
                                    color: '#212529',
                                    padding: 20
                                }
                            },
                            title: {
                                display: true,
                                text: 'Top Contributors Comparison',
                                color: '#212529',
                                font: {
                                    size: 16,
                                    weight: 'bold'
                                }
                            }
                        },
                        scales: {
                            x: {
                                ticks: {
                                    color: '#212529'
                                },
                                grid: {
                                    display: false
                                }
                            },
                            y: {
                                beginAtZero: true,
                                ticks: {
                                    color: '#212529'
                                }
                            }
                        }
                    }
                });

                // ドーナツチャート作成 (Chart.js v3 compatible)
                this.pieChart = new Chart(ctx2, {
                    type: 'doughnut',
                    data: {
                        labels: pieData.labels || [],
                        datasets: [{
                            data: pieData.data || [],
                            backgroundColor: [
                                'rgba(102, 126, 234, 0.9)',
                                'rgba(240, 147, 251, 0.9)',
                                'rgba(79, 172, 254, 0.9)'
                            ],
                            borderColor: [
                                'rgba(102, 126, 234, 1)',
                                'rgba(240, 147, 251, 1)',
                                'rgba(79, 172, 254, 1)'
                            ],
                            borderWidth: 3
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        cutout: '50%',
                        plugins: {
                            legend: {
                                position: 'bottom',
                                labels: {
                                    color: '#212529',
                                    padding: 20
                                }
                            },
                            title: {
                                display: true,
                                text: 'Contributions Distribution',
                                color: '#212529',
                                font: {
                                    size: 16,
                                    weight: 'bold'
                                }
                            }
                        }
                    }
                });

                console.log('Charts created successfully');
                
                // レンダリング完了後、短時間後にフラグをリセット
                setTimeout(() => {
                    this.isRendering = false;
                }, 1000);
                
            } catch (error) {
                console.error('Error rendering charts:', error);
                this.isRendering = false; // エラー時もフラグをリセット
            }
        });
    }
};

// Blazor用のグローバル関数
window.renderCharts = function(chartData, pieData) {
    window.UserInfoChartManager.renderCharts(chartData, pieData);
};

// 初期化
document.addEventListener('DOMContentLoaded', function() {
    window.UserInfoChartManager.initialize();
});