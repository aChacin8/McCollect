import { useState } from "react";
import { useAuth } from "../context/AuthContext";
import { api } from "../api/api";

export default function DeactivateUsersForm({ onBack }) {
  const { token } = useAuth();
  const [userIds, setUserIds] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!userIds.trim()) {
      alert("Please enter at least one user ID");
      return;
    }

    const idsArray = userIds.split(",").map((id) => id.trim());

    setLoading(true);
    try {
      await api.post(
        "/admin/deactivate-users",
        { userIds: idsArray },
        { headers: { Authorization: `Bearer ${token}` } }
      );

      alert("Users deactivated successfully");
      setUserIds("");
      onBack();
    } catch (err) {
      console.error(err);
      alert("Failed to deactivate users");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="card card-body">
      <h5 className="mb-3">Deactivate Users</h5>

      <form onSubmit={handleSubmit}>
        <label className="form-label">User IDs (comma-separated)</label>
        <input
          type="text"
          className="form-control mb-2"
          placeholder="e.g. 123, 456, 789"
          value={userIds}
          onChange={(e) => setUserIds(e.target.value)}
        />

        <div className="d-flex gap-2">
          <button className="btn btn-danger" type="submit" disabled={loading}>
            {loading ? "Deactivating..." : "Deactivate Users"}
          </button>
          <button
            className="btn btn-secondary"
            type="button"
            onClick={onBack}
          >
            Back
          </button>
        </div>
      </form>
    </div>
  );
}
