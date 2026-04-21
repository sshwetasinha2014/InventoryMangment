<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Joli Admin - Responsive Bootstrap Admin Template</title>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link rel="icon" href="favicon.ico" type="image/x-icon" />
    <!-- END META SECTION -->

    <!-- CSS INCLUDE -->
    <link rel="stylesheet" type="text/css" id="theme" href="css/theme-default.css" />
    <!-- EOF CSS INCLUDE -->
    <audio id="audio-alert" src="audio/alert.mp3" preload="auto"></audio>
    <audio id="audio-fail" src="audio/fail.mp3" preload="auto"></audio>
    <!-- END PRELOADS -->

    <!-- START SCRIPTS -->
    <!-- START PLUGINS -->
    <script type="text/javascript" src="js/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="js/plugins/jquery/jquery-ui.min.js"></script>
    <script type="text/javascript" src="js/plugins/bootstrap/bootstrap.min.js"></script>
    <!-- END PLUGINS -->

    <!-- START THIS PAGE PLUGINS-->
    <script type='text/javascript' src='js/plugins/icheck/icheck.min.js'></script>
    <script type="text/javascript" src="js/plugins/mcustomscrollbar/jquery.mCustomScrollbar.min.js"></script>
    <script type="text/javascript" src="js/plugins/scrolltotop/scrolltopcontrol.js"></script>

    <script type="text/javascript" src="js/plugins/morris/raphael-min.js"></script>
    <script type="text/javascript" src="js/plugins/morris/morris.min.js"></script>
    <script type="text/javascript" src="js/plugins/rickshaw/d3.v3.js"></script>
    <script type="text/javascript" src="js/plugins/rickshaw/rickshaw.min.js"></script>
    <script type='text/javascript' src='js/plugins/jvectormap/jquery-jvectormap-1.2.2.min.js'></script>
    <script type='text/javascript' src='js/plugins/jvectormap/jquery-jvectormap-world-mill-en.js'></script>
    <script type='text/javascript' src='js/plugins/bootstrap/bootstrap-datepicker.js'></script>
    <script type="text/javascript" src="js/plugins/owl/owl.carousel.min.js"></script>

    <script type="text/javascript" src="js/plugins/moment.min.js"></script>
    <script type="text/javascript" src="js/plugins/daterangepicker/daterangepicker.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <!-- END THIS PAGE PLUGINS-->

    <!-- START TEMPLATE -->
    <%--<script type="text/javascript" src="js/settings.js"></script>--%>

    <script type="text/javascript" src="js/plugins.js"></script>
    <script type="text/javascript" src="js/actions.js"></script>

    <script type="text/javascript" src="js/demo_dashboard.js"></script>
   
     <%--  <script type="text/javascript">
         
               document.addEventListener('DOMContentLoaded', function () {

    var chartData = <%= InvoiceStatusChartDataJson %>;

            if (!chartData || !chartData.labels || chartData.labels.length === 0) return;

            var ctx = document.getElementById('invoicePaymentChart').getContext('2d');

            new Chart(ctx, {
                type: 'bar',
            data: {
                labels: chartData.labels,
                datasets: [
                    
            {
                label: 'Paid Amount',
            data: chartData.paid,
            backgroundColor: '#28a745' // ✅ ALWAYS GREEN
                },
            {
                label: 'Pending Amount',
            data: chartData.pending,
            backgroundColor: '#dc3545' // ✅ ALWAYS RED
                },
                {
                    label: 'Cancelled Amount',
                    data: chartData.cancelled,
                    backgroundColor: '#ffc107' // e.g., yellow/orange
                }
            ]
        },
            options: {
                responsive: true,
            plugins: {
                title: {
                display: true,
            text: 'Invoice Status-wise Payment'
                },
            tooltip: {
                callbacks: {
                label: function (context) {
                            if (!context.raw || context.raw === 0) return null;
            return context.dataset.label + ': ₹' + context.raw.toLocaleString();
                        }
                    }
                }
            },
            scales: {
                y: {
                beginAtZero: true,
            ticks: {
                callback: function (value) {
                            return '₹' + value;
                        }
                    }
                },
            x: {
                ticks: {
                maxRotation: 45,
            minRotation: 45
                    }
                }
            }
        }
    });
});
       

      
           document.addEventListener('DOMContentLoaded', function () {
               var chartDataJson = '<%= AccountChartDataJson.Replace("'", "\\'") %>';
             if (chartDataJson && chartDataJson !== '{}') {
                 var chartData = JSON.parse(chartDataJson);

                 var ctx = document.getElementById('accountPaymentChart').getContext('2d');
                 new Chart(ctx, {
                     type: 'bar',
                     data: {
                         labels: chartData.labels,
                         datasets: [
                             {
                                 label: 'Paid Amount',
                                 data: chartData.paid,
                                 backgroundColor: '#28a745'
                             },
                             {
                                 label: 'Pending Amount',
                                 data: chartData.pending,
                                 backgroundColor: '#dc3545'
                             }
                         ]
                     },
                     options: {
                         responsive: true,
                         plugins: {
                             legend: { position: 'top' },
                             title: { display: true, text: 'Account-wise Payment Status' }
                         },
                         scales: {
                             y: { beginAtZero: true },
                             x: { ticks: { autoSkip: false, maxRotation: 90, minRotation: 45 } }
                         }
                     }
                 });
             }
           });
           
           document.addEventListener('DOMContentLoaded', function () {
               var chartData = <%= InventoryChartDataJson ?? "{}" %>;

              if (chartData && chartData.labels && chartData.labels.length > 0) {
                  var numericData = chartData.data.map(val => Number(val) || 0);

                  var ctx = document.getElementById('inventoryChart').getContext('2d');

                  new Chart(ctx, {
                      type: 'bar',
                      data: {
                          labels: chartData.labels,
                          datasets: [{
                              label: 'Total Quantity',
                              data: numericData,
                              backgroundColor: numericData.map(val => val === 0 ? '#cccccc' : '#007bff'),
                              borderRadius: 5,
                              barPercentage: 0.3,
                              categoryPercentage: 0.4,
                              minBarLength: 5 // ensures tiny bars visible
                          }]
                      },
                      options: {
                          responsive: true,
                          plugins: {
                              legend: { display: true, position: 'top' },
                              title: {
                                  display: true,
                                  text: 'Purchase Inventory Product Quantity',
                                  font: { size: 18, weight: 'bold' },
                                  padding: { top: 10, bottom: 20 }
                              },
                              tooltip: {
                                  callbacks: {
                                      label: function (context) {
                                          return context.dataset.label + ': ' + context.raw.toLocaleString();
                                      }
                                  }
                              }
                          },
                          scales: {
                              x: {
                                  ticks: { autoSkip: false, maxRotation: 45, minRotation: 30 },
                                  grid: { display: false }
                              },
                              y: {
                                  beginAtZero: true,
                                  suggestedMax: Math.max(...numericData) * 1.2,
                                  suggestedMin: 0,
                                  ticks: { callback: value => value.toLocaleString() },
                                  grid: { color: 'rgba(0,0,0,0.05)', borderDash: [3, 3] }
                              }
                          }
                      }
                  });
              }
          });


       </script>--%>
    <script type="text/javascript">

        // ================= INVOICE CHART =================
        document.addEventListener('DOMContentLoaded', function () {

            var chartData = <%= InvoiceStatusChartDataJson %>;

    // ✅ DEFAULT DATA (0 show karega)
    if (!chartData || !chartData.labels || chartData.labels.length === 0) {
        chartData = {
            labels: ['No Data'],
            paid: [0],
            pending: [0],
            cancelled: [0]
        };
    }

    var ctx = document.getElementById('invoicePaymentChart').getContext('2d');

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: chartData.labels,
            datasets: [
                {
                    label: 'Paid Amount',
                    data: chartData.paid,
                    backgroundColor: '#28a745'
                },
                {
                    label: 'Pending Amount',
                    data: chartData.pending,
                    backgroundColor: '#dc3545'
                },
                {
                    label: 'Cancelled Amount',
                    data: chartData.cancelled || [0],
                    backgroundColor: '#ffc107'
                }
            ]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: 'Invoice Status-wise Payment'
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return context.dataset.label + ': ₹' + context.raw.toLocaleString();
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: function (value) {
                            return '₹' + value;
                        }
                    }
                },
                x: {
                    ticks: {
                        maxRotation: 45,
                        minRotation: 45
                    }
                }
            }
        }
    });
});


        // ================= ACCOUNT CHART =================
        document.addEventListener('DOMContentLoaded', function () {

            var chartDataJson = '<%= AccountChartDataJson.Replace("'", "\\'") %>';
    var chartData;

    // ✅ DEFAULT DATA
    if (!chartDataJson || chartDataJson === '{}' || chartDataJson === '') {
        chartData = {
            labels: ['No Data'],
            paid: [0],
            pending: [0]
        };
    } else {
        chartData = JSON.parse(chartDataJson);

        if (!chartData.labels || chartData.labels.length === 0) {
            chartData = {
                labels: ['No Data'],
                paid: [0],
                pending: [0]
            };
        }
    }

    var ctx = document.getElementById('accountPaymentChart').getContext('2d');

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: chartData.labels,
            datasets: [
                {
                    label: 'Paid Amount',
                    data: chartData.paid,
                    backgroundColor: '#28a745'
                },
                {
                    label: 'Pending Amount',
                    data: chartData.pending,
                    backgroundColor: '#dc3545'
                }
            ]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { position: 'top' },
                title: { display: true, text: 'Account-wise Payment Status' }
            },
            scales: {
                y: { beginAtZero: true },
                x: { ticks: { autoSkip: false, maxRotation: 90, minRotation: 45 } }
            }
        }
    });
});


// ================= INVENTORY CHART =================
document.addEventListener('DOMContentLoaded', function () {

    var chartData = <%= InventoryChartDataJson ?? "{}" %>;

    // ✅ DEFAULT DATA
    if (!chartData || !chartData.labels || chartData.labels.length === 0) {
        chartData = {
            labels: ['No Data'],
            data: [0]
        };
    }

    var numericData = chartData.data.map(val => Number(val) || 0);

    var ctx = document.getElementById('inventoryChart').getContext('2d');

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: chartData.labels,
            datasets: [{
                label: 'Total Quantity',
                data: numericData,
                backgroundColor: numericData.map(val => val === 0 ? '#cccccc' : '#007bff'),
                borderRadius: 5,
                barPercentage: 0.3,
                categoryPercentage: 0.4,
                minBarLength: 5
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: true, position: 'top' },
                title: {
                    display: true,
                    text: 'Purchase Inventory Product Quantity',
                    font: { size: 18, weight: 'bold' },
                    padding: { top: 10, bottom: 20 }
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            return context.dataset.label + ': ' + context.raw.toLocaleString();
                        }
                    }
                }
            },
            scales: {
                x: {
                    ticks: { autoSkip: false, maxRotation: 45, minRotation: 30 },
                    grid: { display: false }
                },
                y: {
                    beginAtZero: true,
                    suggestedMax: Math.max(...numericData) * 1.2,
                    ticks: { callback: value => value.toLocaleString() }
                }
            }
        }
    });
});

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
    /* Background and Card Styles */
    body { background-color: #f4f7f6; }
    .card { border: none; border-radius: 10px; transition: transform 0.2s; }
    .card:hover { transform: translateY(-3px); }
    
    /* Widget Improvements */
    .widget { border-radius: 8px; box-shadow: 0 4px 15px rgba(0,0,0,0.05); }
    .widget-title { font-weight: 600; color: #333; font-size: 15px; }
    .widget-int { font-size: 24px !important; font-weight: 700; color: #1b1e24; }
    
    /* Chart Container Refinement */
    .chart-container { 
        padding: 10px; 
        position: relative; 
    }

    /* GridView Modern Look */
    .table thead th {
        background-color: #33414e !important;
        color: #ffffff;
        text-transform: uppercase;
        font-size: 12px;
        letter-spacing: 0.5px;
        border: none;
        padding: 15px;
    }
    .table tbody td {
        vertical-align: middle;
        padding: 12px;
        border-color: #f1f1f1;
    }
    /* Account Ledger Card */
.ledger-card {
    border-radius: 10px;
    overflow: hidden;
    box-shadow: 0 4px 18px rgba(0,0,0,0.08);
}

/* Card Header */
.ledger-header {
    background: linear-gradient(90deg,#007bff,#0056b3);
    color: #fff;
    font-weight: 600;
    font-size: 16px;
    padding: 14px 20px;
}

/* Table Style */
.ledger-table {
    border: 2px solid #007bff;
}

/* Header */
.ledger-table thead th {
    background-color: #eef5ff;
    color: #003366;
    font-weight: 600;
    border: 1px solid #007bff !important;
    padding: 14px;
}

/* Cells */
.ledger-table td {
    border: 1px solid #007bff !important;
    padding: 12px;
}

/* Alternate Row */
.ledger-table tbody tr:nth-child(even) {
    background-color: #f8fbff;
}

/* Hover */
.ledger-table tbody tr:hover {
    background-color: #e6f0ff;
    transition: 0.2s;
}

    /* Spacing fixes */
    .g-3, .row { --bs-gutter-x: 1.5rem; --bs-gutter-y: 1.5rem; }
</style>
    <ul class="breadcrumb mb-3"></ul>

    <!-- START WIDGETS -->
    <div class="row g-3 mb-4"> <!-- added gap -->
        <div class="col-md-3">
            <!-- WIDGET SLIDER -->
            <div class="widget widget-default widget-carousel h-100">
                <div class="owl-carousel" id="owl-example">
                    <div>
                        <div class="widget-title">Total Visitors</div>
                        <div class="widget-subtitle">27/08/2014 15:23</div>
                        <div class="widget-int">0</div>
                    </div>
                    <div>
                        <div class="widget-title">Returned</div>
                        <div class="widget-subtitle">Visitors</div>
                        <div class="widget-int">0</div>
                    </div>
                    <div>
                        <div class="widget-title">New</div>
                        <div class="widget-subtitle">Visitors</div>
                        <div class="widget-int">1,977</div>
                    </div>
                </div>
                <div class="widget-controls">
                    <a href="#" class="widget-control-right widget-remove" data-toggle="tooltip" data-placement="top" title="Remove Widget"><span class="fa fa-times"></span></a>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <!-- WIDGET MESSAGES -->
            <div class="widget widget-default widget-item-icon h-100" onclick="location.href='pages-messages.html';">
                <div class="widget-item-left"><span class="fa fa-envelope"></span></div>
                <div class="widget-data">
                    <div class="widget-int num-count">0</div>
                    <div class="widget-title">New messages</div>
                    <div class="widget-subtitle">In your mailbox</div>
                </div>
                <div class="widget-controls">
                    <a href="#" class="widget-control-right widget-remove" data-toggle="tooltip" data-placement="top" title="Remove Widget"><span class="fa fa-times"></span></a>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <!-- WIDGET REGISTERED USERS -->
            <div class="widget widget-default widget-item-icon h-100" onclick="location.href='pages-address-book.html';">
                <div class="widget-item-left"><span class="fa fa-user"></span></div>
                <div class="widget-data">
                    <div class="widget-int num-count">0</div>
                    <div class="widget-title">Registered users</div>
                    <div class="widget-subtitle">On your website</div>
                </div>
                <div class="widget-controls">
                    <a href="#" class="widget-control-right widget-remove" data-toggle="tooltip" data-placement="top" title="Remove Widget"><span class="fa fa-times"></span></a>
                </div>
            </div>
        </div>

        <div class="col-md-3">
            <!-- WIDGET CLOCK -->
            <div class="widget widget-info widget-padding-sm h-100">
                <div class="widget-big-int plugin-clock">00:00</div>
                <div class="widget-subtitle plugin-date">Loading...</div>
                <div class="widget-controls">
                    <a href="#" class="widget-control-right widget-remove" data-toggle="tooltip" data-placement="left" title="Remove Widget"><span class="fa fa-times"></span></a>
                </div>
                <div class="widget-buttons widget-c3">
                    <div class="col"><a href="#"><span class="fa fa-clock-o"></span></a></div>
                    <div class="col"><a href="#"><span class="fa fa-bell"></span></a></div>
                    <div class="col"><a href="#"><span class="fa fa-calendar"></span></a></div>
                </div>
            </div>
        </div>
    </div>
    <!-- END WIDGETS -->

    <!-- START CHARTS -->
    <div class="row g-3 mb-4">
        <div class="col-md-6">
            <div class="card widget widget-default h-100">

                <div class="card-header widget-title">Invoice Status-wise Payment</div>
                <div class="card-body">
                    <div class="chart-container" style="height:300px;">
                        <canvas id="invoicePaymentChart"></canvas>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-6">
            <div class="card widget widget-default h-100">
                <div class="card-header widget-title">Account-wise Payment Status</div>
                <div class="card-body">
                    <div class="chart-container" style="height:300px;">
                        <canvas id="accountPaymentChart"></canvas>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-md-6">
            <div class="card widget widget-default h-100">
                <div class="card-header widget-title">Purchase Inventory Product Quantity</div>
                <div class="card-body">
                    <div class="chart-container" style="height:300px;">
                        <canvas id="inventoryChart"></canvas>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- END CHARTS -->

    <!-- START GRID -->
   <%-- <div class="container mt-4">
        <div class="card shadow-sm">
            <div class="card-header widget-title">Account Ledger</div>
            <div class="card-body p-0">
                <asp:GridView ID="gvAccountLedger" runat="server" AutoGenerateColumns="False" CssClass="table table-hover mb-0"
                    HeaderStyle-CssClass="thead-dark text-center" RowStyle-CssClass="text-center">
                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Account Name" />
                        <asp:BoundField DataField="TotalInvoiceAmount" HeaderText="Total Invoice Amount" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="TotalPaidAmount" HeaderText="Paid Amount" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Balance" HeaderText="Balance" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="TotalAdvanceAmount" HeaderText="Advance Amount" DataFormatString="{0:N2}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>--%>
    <div class="container-fluid mt-4">
    <div class="card ledger-card">

        <div class="ledger-header">
            Account Ledger
        </div>

        <div class="card-body p-0">

            <asp:GridView ID="gvAccountLedger" runat="server"
                AutoGenerateColumns="False"
                CssClass="table ledger-table mb-0"
                HeaderStyle-CssClass="text-center"
                RowStyle-CssClass="text-center">

                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Account Name" />
                    <asp:BoundField DataField="TotalInvoiceAmount" HeaderText="Total Invoice Amount" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="TotalPaidAmount" HeaderText="Paid Amount" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="Balance" HeaderText="Balance" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="TotalAdvanceAmount" HeaderText="Advance Amount" DataFormatString="{0:N2}" />
                </Columns>

            </asp:GridView>

        </div>

    </div>
</div>
    <!-- END GRID -->

</asp:Content>
