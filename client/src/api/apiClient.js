export async function apiRequest(path, options = {}, accessToken = "") {
  const headers = new Headers(options.headers);
  if (options.body && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }
  if (accessToken) {
    headers.set("Authorization", `Bearer ${accessToken}`);
  }

  const response = await fetch(path, { ...options, headers });
  const responseText = response.status === 204 ? "" : await response.text();
  let data = null;

  if (responseText) {
    try {
      data = JSON.parse(responseText);
    } catch {
      throw new Error("The API returned an invalid response.");
    }
  }

  if (!response.ok) {
    const validationErrors = data?.errors
      ? Object.values(data.errors).flat().join(" ")
      : "";
    throw new Error(
      data?.detail ||
        data?.message ||
        validationErrors ||
        data?.title ||
        `Request failed with HTTP ${response.status}.`,
    );
  }

  return data;
}
