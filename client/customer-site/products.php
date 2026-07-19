<?php
require_once __DIR__ . '/../shared/layout.php';
page_header('Products', 'Customer Website');
?>
<section class="section-title">
    <div>
        <h1>Blanket Products</h1>
        <p>Choose blankets for the customer cart.</p>
    </div>
    <a class="button secondary" href="cart.php">View cart</a>
</section>
<section class="grid" data-products></section>
<script src="../shared/assets/js/api.js"></script>
<script src="../shared/assets/js/products.js"></script>
<?php page_footer(); ?>
