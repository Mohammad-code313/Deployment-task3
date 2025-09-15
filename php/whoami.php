<?php
header('Content-Type: application/json');
echo json_encode([
  "studentId" => "103806201",
  "banner"    => getenv("BANNER_MESSAGE") ?: "Php app for HD task",
  "php"       => phpversion(),
  "timeUtc"   => gmdate("Y-m-d\TH:i:s\Z")
], JSON_PRETTY_PRINT);
