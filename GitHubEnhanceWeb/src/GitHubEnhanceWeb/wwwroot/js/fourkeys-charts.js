// Four Keys DevOps Metrics Chart Management
window.FourKeysChartManager = {
    deploymentChart: null,
    leadTimeChart: null,
    isRendering: false,
    
    initialize: function() {
        console.log('Four Keys Chart Manager initialized');
        
        this.waitForChartJS(() => {
            console.log('Chart.js ready for Four Keys metrics');
        });
    },
    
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
    
    renderCharts: function(deploymentData, leadTimeData) {
        if (this.isRendering) {
            console.log('Four Keys chart rendering already in progress, skipping...');
            return;
        }
        
        console.log('Starting Four Keys chart rendering');
        this.isRendering = true;
        
        this.waitForChartJS(() => {
            try {
                // 既存チャートの削除
                if (this.deploymentChart) {
                    this.deploymentChart.destroy();
                    this.deploymentChart = null;
                }
                if (this.leadTimeChart) {
                    this.leadTimeChart.destroy();
                    this.leadTimeChart = null;
                }

                // DOM要素の確認
                const deploymentCtx = document.getElementById('deploymentChart');
                const leadTimeCtx = document.getElementById('leadTimeChart');
                
                if (!deploymentCtx || !leadTimeCtx) {
                    console.error('Four Keys chart canvas elements not found');
                    this.isRendering = false;
                    return;
                }

                // デプロイ頻度チャート
                this.deploymentChart = new Chart(deploymentCtx, {
                    type: 'line',
                    data: deploymentData,
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'top',
                                labels: {
                                    color: '#212529',
                                    font: {
                                        size: 12
                                    }
                                }
                            },
                            title: {
                                display: false
                            }
                        },
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Week',
                                    color: '#666'
                                },
                                ticks: {
                                    color: '#666',
                                    maxTicksLimit: 10
                                },
                                grid: {
                                    display: true,
                                    color: 'rgba(0,0,0,0.1)'
                                }
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Deployments',
                                    color: '#666'
                                },
                                beginAtZero: true,
                                ticks: {
                                    color: '#666',
                                    stepSize: 1
                                },
                                grid: {
                                    display: true,
                                    color: 'rgba(0,0,0,0.1)'
                                }
                            }
                        },
                        elements: {
                            point: {
                                radius: 4,
                                hoverRadius: 6
                            },
                            line: {
                                tension: 0.3
                            }
                        }
                    }
                });

                // リードタイムチャート
                this.leadTimeChart = new Chart(leadTimeCtx, {
                    type: 'line',
                    data: leadTimeData,
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'top',
                                labels: {
                                    color: '#212529',
                                    font: {
                                        size: 12
                                    }
                                }
                            },
                            title: {
                                display: false
                            }
                        },
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Week',
                                    color: '#666'
                                },
                                ticks: {
                                    color: '#666',
                                    maxTicksLimit: 10
                                },
                                grid: {
                                    display: true,
                                    color: 'rgba(0,0,0,0.1)'
                                }
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Lead Time (Hours)',
                                    color: '#666'
                                },
                                beginAtZero: true,
                                ticks: {
                                    color: '#666',
                                    callback: function(value) {
                                        if (value < 24) {
                                            return value.toFixed(1) + 'h';
                                        } else if (value < 168) {
                                            return (value / 24).toFixed(1) + 'd';
                                        } else {
                                            return (value / 168).toFixed(1) + 'w';
                                        }
                                    }
                                },
                                grid: {
                                    display: true,
                                    color: 'rgba(0,0,0,0.1)'
                                }
                            }
                        },
                        elements: {
                            point: {
                                radius: 4,
                                hoverRadius: 6
                            },
                            line: {
                                tension: 0.3
                            }
                        }
                    }
                });

                console.log('Four Keys charts created successfully');
                
                setTimeout(() => {
                    this.isRendering = false;
                }, 1000);
                
            } catch (error) {
                console.error('Error rendering Four Keys charts:', error);
                this.isRendering = false;
            }
        });
    }
};

// Blazor用のグローバル関数
window.renderFourKeysCharts = function(deploymentData, leadTimeData) {
    window.FourKeysChartManager.renderCharts(deploymentData, leadTimeData);
};

// 初期化
document.addEventListener('DOMContentLoaded', function() {
    window.FourKeysChartManager.initialize();
});