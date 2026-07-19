<?php
require_once __DIR__ . '/config.php';

function page_header(string $title, string $appName): void
{
    global $apiBase;
    ?>
<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title><?php echo htmlspecialchars($title); ?> | Cozy Comfort</title>
    <link rel="stylesheet" href="../shared/assets/css/styles.css">
    <script>
        window.COZY_API_BASE = <?php echo json_encode($apiBase); ?>;
    </script>
</head>
<body>
<header class="topbar">
    <a class="brand" href="../customer-site/index.php">
        <span class="brand-mark">CC</span>
        <span>
            <strong>Cozy Comfort</strong>
            <small><?php echo htmlspecialchars($appName); ?></small>
        </span>
    </a>
    <nav>
        <a href="../customer-site/index.php">Home</a>
        <a href="../customer-site/products.php">Products</a>
        <a href="../customer-site/cart.php">Cart</a>
        <a href="../seller-admin/login.php">Seller</a>
        <a href="../distributor-admin/login.php">Distributor</a>
        <a href="../manufacturer-admin/login.php">Manufacturer</a>
    </nav>
</header>
<main class="page-shell">
    <?php
}

function page_footer(): void
{
    ?>
</main>
<footer class="footer">
    <span>&copy; 2026 Cozy Comfort. Premium blankets for comfort.</span>
</footer>
</body>
</html>
    <?php
}
?>
