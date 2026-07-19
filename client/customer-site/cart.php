<?php
require_once __DIR__ . '/../shared/layout.php';
page_header('Cart', 'Customer Website');
?>
<section class="section-title">
    <div>
        <h1>Cart</h1>
        <p>Update quantities and checkout without customer login.</p>
    </div>
    <a class="button secondary" href="products.php">Continue shopping</a>
</section>

<div data-cart></div>

<section class="form-panel">
    <h2>Checkout</h2>
    <form data-checkout>
        <div class="form-grid">
            <label>Customer name
                <input name="customerName" required placeholder="Customer name">
            </label>
            <label>Email
                <input name="customerEmail" type="email" required placeholder="customer@example.com">
            </label>
        </div>
        <div class="actions" style="margin-top: 14px;">
            <button>Place order request</button>
        </div>
    </form>
    <div data-checkout-message></div>
</section>

<script src="../shared/assets/js/api.js"></script>
<script src="../shared/assets/js/cart.js"></script>
<?php page_footer(); ?>
