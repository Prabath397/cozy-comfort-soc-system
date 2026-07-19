<?php
require_once __DIR__ . '/../shared/layout.php';
page_header('Home', 'Customer Website');
?>
<section class="hero">
    <div>
        <h1>Cozy Comfort</h1>
        <p>Browse high-quality blankets and send an order request directly into the seller, distributor, and manufacturer service workflow.</p>
        <div class="actions">
            <a class="button" href="products.php">Shop blankets</a>
            <a class="button secondary" href="../seller-admin/login.php">Open seller dashboard</a>
        </div>
    </div>
</section>

<section class="section-title">
    <div>
        <h2>Service-oriented order flow</h2>
        <p>Customer requests are processed through seller inventory, distributor stock, and manufacturer capacity.</p>
    </div>
</section>
<div class="grid">
    <article class="card"><div class="card-body"><h3>Seller service</h3><p class="muted">Receives customer orders and checks seller stock first.</p></div></article>
    <article class="card"><div class="card-body"><h3>Distributor service</h3><p class="muted">Allocates distributor stock or escalates shortages to the factory.</p></div></article>
    <article class="card"><div class="card-body"><h3>Manufacturer service</h3><p class="muted">Confirms factory stock, production capacity, and lead times.</p></div></article>
</div>
<?php page_footer(); ?>
