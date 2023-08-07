export const configuration = {
  client_id: "hoken_web_client",
  redirect_uri: window.location.origin + "/authentication/callback",
  silent_redirect_uri:
    window.location.origin + "/authentication/silent-callback",
  scope: "openid profile email offline_access", // offline_access scope allow your client to retrieve the refresh_token
  authority: "http://localhost:8080/realms/hoken",
  service_worker_relative_url: "/OidcServiceWorker.js", // just comment that line to disable service worker mode
  service_worker_only: false,
};