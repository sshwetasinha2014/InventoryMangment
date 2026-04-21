<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SideUserControl.ascx.cs" Inherits="SideUserControl" %>
<script>
    $(document).ready(function () {
        // Remove toggled class on load
        $('.page-container').removeClass('page-navigation-toggled');

        // Stop the toggle from happening on menu click
        $('.x-navigation li.xn-openable > a').off('click');

        // Prevent the sidebar from collapsing when any menu is clicked
        $('.x-navigation li > a').on('click', function (e) {
            e.stopPropagation();

        });

        // Disable the toggle button completely (optional)
        $('.x-navigation-control').off('click');
    });

</script>
<style>
    .page-container .page-sidebar {
        width: 220px !important;
        min-width: 220px !important;
        max-width: 220px !important;
        overflow-y: auto;
    }

    .page-container.page-navigation-toggled .page-sidebar {
        width: 220px !important; /* override the template collapsing */
    }

    .page-container .page-content {
        margin-left: 220px !important;
    }
</style>


<!-- START PAGE SIDEBAR -->
<div class="page-sidebar">
    <!-- START X-NAVIGATION -->
    <ul class="x-navigation">
        <li class="xn-logo">
            <a href="index.html">Joli Admin</a>
            <%--<a href="#" class="x-navigation-control"></a>--%>
            <a href="javascript:void(0)" class="x-navigation-control"></a>
        </li>
        <li class="xn-profile">
            <a href="#" class="profile-mini">
                <img src="assets/images/users/Hello1.jpg" alt="John Doe" />
            </a>
            <div class="profile">
                <div class="profile-image">
                    <img src="assets/images/users/Hello1.jpg" alt="John Doe" />
                </div>
                <%-- <div class="profile-data">
                                <div class="profile-data-name">John Doe</div>
                                <div class="profile-data-title">Web Developer/Designer</div>
                            </div>--%>
                <div class="profile-controls">
                    <a href="pages-profile.html" class="profile-control-left"><span class="fa fa-info"></span></a>
                    <a href="pages-messages.html" class="profile-control-right"><span class="fa fa-envelope"></span></a>
                </div>
            </div>
        </li>

        <li class="active">
            <a href="Default.aspx"><span class="fa fa-desktop"></span><span class="xn-text">Dashboard</span></a>
        </li>

        <li class="xn-openable">
            <a href="#"><span class="fa fa-files-o"></span><span class="xn-text">Inventory</span></a>
            <ul>
                <li><a href="ProductInventoryList.aspx"><span class="fa fa-image"></span>Inventory Details</a></li>
                <li><a href="StockInventory.aspx"><span class="fa fa-image"></span>Stock Inventory</a></li>
                <li><a href="Warehouse.aspx"><span class="fa fa-image"></span>Add Warehouse</a></li>
            </ul>
        </li>
        <li class="xn-openable">
            <a href="#"><span class="fa fa-files-o"></span><span class="xn-text">Procurement</span></a>
            <ul>
                <li><a href="ProductInventoryList.aspx"><span class="fa fa-image"></span>Purchase Inventory</a></li>
                <li><a href="StockInventory.aspx"><span class="fa fa-image"></span>Purchase Inventory list</a></li>
                <li><a href="Warehouse.aspx"><span class="fa fa-image"></span>Add Accoun</a></li>
            </ul>
        </li>
        <li class="xn-openable">
            <a href="#"><span class="fa fa-files-o"></span><span class="xn-text">Sales</span></a>
            <ul>
                <li><a href="OrderHeader.aspx"><span class="fa fa-image"></span>Add OrderHeader</a></li>
                <li><a href="OrderList.aspx"><span class="fa fa-image"></span>Order List</a></li>
                <li><a href="InvoiceList.aspx"><span class="fa fa-image"></span>All Invoice</a></li>
                <li><a href="PaymentReceive.aspx"><span class="fa fa-image"></span>Payments</a></li>
            </ul>
        </li>
        <li class="xn-openable">
            <a href="#"><span class="fa fa-files-o"></span><span class="xn-text">Production</span></a>
            <ul>
                <li><a href="ProductionIssue.aspx"><span class="fa fa-image"></span>Issue to Assembly Line</a></li>
                <li><a href="ProductionIssueList.aspx"><span class="fa fa-image"></span>Assembly Issue List</a></li>
            </ul>
        </li>

        <li class="xn-openable">
            <a href="#"><span class="fa fa-files-o"></span><span class="xn-text">Accounts</span></a>
            <ul>

                <li><a href="AccountLedger.aspx"><span class="fa fa-image"></span>Account Ledger</a></li>
                <li><a href="Ledger.aspx"><span class="fa fa-image"></span>Company Ledger</a></li>
            </ul>
        </li>
        <li class="xn-openable">
            <a href="#"><span class="fa fa-files-o"></span><span class="xn-text">Master Managent</span></a>
            <ul>
                <%--   <li><a href="Registration.aspx"><span class="fa fa-image"></span>Product Installation</a></li>--%>
                <%--   <li><a href="MyProfile.aspx"><span class="fa fa-image"></span>My Profile</a></li>--%>
                <li><a href="AddUser.aspx"><span class="fa fa-image"></span>Add User</a></li>
                <li><a href="AddProduct.aspx"><span class="fa fa-image"></span>Add Products</a></li>
                <li><a href="AddAccount.aspx"><span class="fa fa-image"></span>Add Account</a></li>
                <li><a href="Warehouse.aspx"><span class="fa fa-image"></span>Add Warehouse</a></li>
                <li><a href="AddContact.aspx"><span class="fa fa-image"></span>Add Contact</a></li>

            </ul>

        </li>
        <%--      <li class="xn-openable">
                        <a href="#"><span class="fa fa-file-text-o"></span> <span class="xn-text">Layouts</span></a>
                        <ul>
                            <li><a href="layout-boxed.html">Boxed</a></li>
                            <li><a href="layout-nav-toggled.html">Navigation Toggled</a></li>
                            <li><a href="layout-nav-top.html">Navigation Top</a></li>
                            <li><a href="layout-nav-right.html">Navigation Right</a></li>
                            <li><a href="layout-nav-top-fixed.html">Top Navigation Fixed</a></li>                            
                            <li><a href="layout-nav-custom.html">Custom Navigation</a></li>
                            <li><a href="layout-frame-left.html">Frame Left Column</a></li>
                            <li><a href="layout-frame-right.html">Frame Right Column</a></li>
                            <li><a href="layout-search-left.html">Search Left Side</a></li>
                            <li><a href="blank.html">Blank Page</a></li>
                        </ul>
                    </li>--%>
    </ul>
    <!-- END X-NAVIGATION -->
</div>

<!-- END PAGE SIDEBAR -->
