<?php
$sid    = "103806201";
$banner = getenv("BANNER_MESSAGE") ?: "Php app for HD task";
$ver    = phpversion();
$time   = gmdate("Y-m-d H:i:s") . " UTC";
?>
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <title>Azure Deployment — PHP (Linux)</title>
  <style>
    body{font-family:Arial,Helvetica,sans-serif;background:#f9f9fb;color:#222;margin:0;padding:2rem}
    h1{color:#0a7ac2;margin-top:0}
    .card{background:#fff;border:1px solid #e5e5e5;border-radius:10px;padding:16px 20px;margin-bottom:14px;box-shadow:0 2px 6px rgba(0,0,0,.05)}
    a{color:#0a7ac2;text-decoration:none;font-weight:600}
    a:hover{text-decoration:underline}
    .muted{color:#666}
  </style>
</head>
<body>
  <h1>Azure Deployment — PHP (Linux)</h1>
  <div class="card">
    <p><strong>Student ID:</strong> <?= htmlspecialchars($sid) ?></p>
    <p><strong>Banner:</strong> <?= htmlspecialchars($banner) ?></p>
    <p class="muted">PHP <?= htmlspecialchars($ver) ?> · <?= htmlspecialchars($time) ?></p>
  </div>
  <div class="card">
    <p>Try the endpoints:</p>
    <ul>
      <li><a href="/whoami.php">/whoami.php</a> — JSON identity endpoint</li>
      <li><a href="/healthz.php">/healthz.php</a> — Health check</li>
    </ul>
  </div>
</body>
</html>
