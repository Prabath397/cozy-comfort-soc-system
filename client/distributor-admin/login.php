<?php
require_once __DIR__ . '/../shared/layout.php';
page_header('Distributor Login', 'Distributor Admin');
?>
<section class="section-title">
    <div>
        <h1>Distributor Dashboard Login</h1>
    </div>
</section>
<section class="form-panel">
    <form data-login data-role="Distributor">
        <div class="form-grid">
            <label>Username <input name="username" autocomplete="username" required></label>
            <label>Password <input name="password" type="password" autocomplete="current-password" required></label>
        </div>
        <div class="actions" style="margin-top: 14px;"><button>Login</button></div>
    </form>
    <div data-login-message></div>
</section>
<script src="../shared/assets/js/api.js"></script>
<script src="../shared/assets/js/login.js"></script>
<?php page_footer(); ?>
