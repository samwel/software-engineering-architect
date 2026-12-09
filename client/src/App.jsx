import { useEffect, useRef, useState } from "react";
import { apiRequest } from "./api/apiClient.js";

export default function App() {
  const emailInputRef = useRef(null);
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [accessToken, setAccessToken] = useState("");
  const [profile, setProfile] = useState(null);
  const [customers, setCustomers] = useState([]);
  const [customerName, setCustomerName] = useState("");
  const [customerEmail, setCustomerEmail] = useState("");
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  useEffect(() => {
    emailInputRef.current?.focus();
  }, []);

  async function handleRegister() {
    setError("");
    setNotice("");
    try {
      await apiRequest("/api/auth/register", {
        method: "POST",
        body: JSON.stringify({ email, password }),
      });
      setNotice("Account created with the Customer role. Sign in to continue.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleLogin(event) {
    event.preventDefault();
    setError("");
    setNotice("");
    try {
      const login = await apiRequest("/api/identity/login?useCookies=false", {
        method: "POST",
        body: JSON.stringify({ email, password }),
      });
      if (!login?.accessToken) {
        throw new Error("The sign-in response did not include an access token.");
      }

      const [currentProfile, customerList] = await Promise.all([
        apiRequest("/api/auth/me", {}, login.accessToken),
        apiRequest("/api/customers", {}, login.accessToken),
      ]);
      setAccessToken(login.accessToken);
      setProfile(currentProfile);
      setCustomers(customerList);
      setPassword("");
      setNotice("Signed in successfully.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  function handleLogout() {
    setAccessToken("");
    setProfile(null);
    setCustomers([]);
    setCustomerName("");
    setCustomerEmail("");
    setEditingId(null);
    setNotice("Signed out. The access token was cleared from memory.");
    setError("");
  }

  async function handleSaveCustomer(event) {
    event.preventDefault();
    setError("");
    setNotice("");
    const isEditing = editingId !== null;
    try {
      const customer = await apiRequest(
        isEditing ? `/api/customers/${editingId}` : "/api/customers",
        {
          method: isEditing ? "PUT" : "POST",
          body: JSON.stringify({ name: customerName, email: customerEmail }),
        },
        accessToken,
      );
      setCustomers((current) =>
        isEditing
          ? current.map((item) => (item.id === customer.id ? customer : item))
          : [...current, customer].sort((a, b) =>
              a.name.localeCompare(b.name),
            ),
      );
      setCustomerName("");
      setCustomerEmail("");
      setEditingId(null);
      setNotice(isEditing ? "Customer updated." : "Customer created.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  function startEditing(customer) {
    setEditingId(customer.id);
    setCustomerName(customer.name);
    setCustomerEmail(customer.email);
    setError("");
    setNotice("");
  }

  async function handleDelete(customerId) {
    setError("");
    setNotice("");
    try {
      await apiRequest(
        `/api/customers/${customerId}`,
        { method: "DELETE" },
        accessToken,
      );
      setCustomers((current) =>
        current.filter((customer) => customer.id !== customerId),
      );
      setNotice("Customer deleted.");
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  const canCreateCustomers =
    profile?.roles.includes("Admin") || profile?.roles.includes("Customer");

  return (
    <main className="page">
      <section className="card">
        <p className="eyebrow">CUSTOMER PROJECT</p>
        <h1>Customer management</h1>
        <p className="intro">
          ASP.NET Core Identity protects the API. Access is checked on the
          server for every customer record.
        </p>

        {error && (
          <div className="notice error-notice" role="alert">
            {error}
          </div>
        )}
        {notice && (
          <div className="notice success-notice" role="status">
            {notice}
          </div>
        )}

        {!accessToken ? (
          <form className="form" onSubmit={handleLogin}>
            <div className="input-group">
              <label htmlFor="account-email">Email</label>
              <input
                ref={emailInputRef}
                id="account-email"
                type="email"
                autoComplete="email"
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                required
              />
            </div>
            <div className="input-group">
              <label htmlFor="account-password">Password</label>
              <input
                id="account-password"
                type="password"
                autoComplete="current-password"
                minLength={12}
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                required
              />
              <span className="field-hint">Use at least 12 characters.</span>
            </div>
            <div className="button-row">
              <button className="primary-button" type="submit">
                Sign in
              </button>
              <button
                className="secondary-button"
                type="button"
                onClick={handleRegister}
              >
                Create Customer account
              </button>
            </div>
          </form>
        ) : (
          <>
            <div className="account-bar">
              <div>
                <strong>{profile?.email}</strong>
                <span className="role-list">{profile?.roles.join(", ")}</span>
              </div>
              <button
                className="secondary-button"
                type="button"
                onClick={handleLogout}
              >
                Sign out
              </button>
            </div>

            {(canCreateCustomers || editingId !== null) && (
              <form className="form customer-form" onSubmit={handleSaveCustomer}>
                <h2>{editingId ? "Edit customer" : "Add a customer"}</h2>
                <div className="input-group">
                  <label htmlFor="customer-name">Name</label>
                  <input
                    id="customer-name"
                    maxLength={120}
                    value={customerName}
                    onChange={(event) => setCustomerName(event.target.value)}
                    required
                  />
                </div>
                <div className="input-group">
                  <label htmlFor="customer-email">Customer email</label>
                  <input
                    id="customer-email"
                    type="email"
                    maxLength={254}
                    value={customerEmail}
                    onChange={(event) => setCustomerEmail(event.target.value)}
                    required
                  />
                </div>
                <div className="button-row">
                  <button className="primary-button" type="submit">
                    {editingId ? "Save changes" : "Create customer"}
                  </button>
                  {editingId && (
                    <button
                      className="secondary-button"
                      type="button"
                      onClick={() => {
                        setEditingId(null);
                        setCustomerName("");
                        setCustomerEmail("");
                      }}
                    >
                      Cancel
                    </button>
                  )}
                </div>
              </form>
            )}

            <section className="customer-list" aria-labelledby="customer-list-title">
              <h2 id="customer-list-title">Customers</h2>
              {customers.length === 0 ? (
                <p className="empty-state">No customer records yet.</p>
              ) : (
                <ul>
                  {customers.map((customer) => (
                    <li key={customer.id} className="customer-item">
                      <div>
                        <strong>{customer.name}</strong>
                        <span>{customer.email}</span>
                      </div>
                      <div className="button-row compact-actions">
                        <button
                          className="text-button"
                          type="button"
                          onClick={() => startEditing(customer)}
                        >
                          Edit
                        </button>
                        {profile?.roles.includes("Admin") && (
                          <button
                            className="text-button delete-button"
                            type="button"
                            onClick={() => handleDelete(customer.id)}
                          >
                            Delete
                          </button>
                        )}
                      </div>
                    </li>
                  ))}
                </ul>
              )}
            </section>
          </>
        )}

        <p className="hint">
          Customer records are stored in the local SQLite database. The access
          token stays in memory and is discarded when you sign out or reload.
        </p>
      </section>
    </main>
  );
}
