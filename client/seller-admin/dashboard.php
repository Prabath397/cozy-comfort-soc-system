<?php
require_once __DIR__ . '/../shared/layout.php';
page_header('Seller Dashboard', 'Seller Admin');
?>
<section class="section-title">
    <div>
        <h1>Seller Dashboard</h1>
        <p>Signed in as <strong data-user></strong></p>
    </div>
    <button class="secondary" data-logout>Logout</button>
</section>

<section class="dashboard-layout" data-dashboard="Seller">
    <div class="stats" data-stats></div>
    <section class="form-panel">
        <h2>Create distributor request</h2>
        <form data-manual-request>
            <div class="form-grid">
                <label>Product <select name="blanketModelId" data-product-options></select></label>
                <label>Quantity <input type="number" name="quantity" min="1" value="10" required></label>
                <label>Notes <input name="notes" placeholder="Reason for request"></label>
            </div>
            <div class="actions" style="margin-top: 14px;"><button>Send request</button></div>
        </form>
    </section>
    <section class="table-panel"><h2>Customer orders</h2><div class="list" data-orders></div></section>
    <section class="table-panel"><h2>Service requests</h2><div class="list" data-requests></div></section>
    <section class="table-panel"><h2>Seller inventory</h2><div data-inventory></div></section>
    <section class="table-panel"><h2>Notifications</h2><div class="list" data-notifications></div></section>
</section>
<script src="../shared/assets/js/api.js"></script>
<script src="../shared/assets/js/dashboard.js"></script>
<?php page_footer(); ?>
