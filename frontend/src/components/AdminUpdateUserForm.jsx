import { useState } from "react";
import { useMutation } from "@tanstack/react-query";
import { adminUpdateUser } from "../services/admin.js";
import { useAuth } from "../context/AuthContext.jsx";

export default function AdminUpdateUserForm({ onSuccess, onCancel, onBack }) {
    const { token } = useAuth();

    const [form, setForm] = useState({
        userId: "",
        firstName: "",
        lastName: "",
        phoneNumber: "",
        address: "",
        status: 1,
        isAdmin: false,
    });

    const mutation = useMutation({
        mutationFn: (data) => adminUpdateUser(token, data),
        onSuccess: () => {
            alert("User updated successfully");
            onSuccess?.();
        },
        onError: (err) => {
            console.error(err);
            alert(err.response?.data?.message || "Error updating user");
        },
    });

    function handleChange(e) {
        const { name, value, type, checked } = e.target;
        setForm({
            ...form,
            [name]: type === "checkbox" ? checked : value,
        });
    }

    function submit(e) {
        e.preventDefault();
        if (!form.userId) return alert("User ID is required");

        const payload = {
            userId: form.userId,
            status: form.status ? parseInt(form.status) : undefined,
            isAdmin: form.isAdmin,
        };

        if (form.firstName) payload.firstName = form.firstName;
        if (form.lastName) payload.lastName = form.lastName;
        if (form.phoneNumber) payload.phoneNumber = form.phoneNumber;
        if (form.address) payload.address = form.address;

        mutation.mutate(payload);
    }

    return (
        <form onSubmit={submit} className="card card-body mt-3">
            <input
                name="userId"
                className="form-control mb-2"
                placeholder="User ID"
                value={form.userId}
                onChange={handleChange}
            />

            <input
                name="firstName"
                className="form-control mb-2"
                placeholder="First Name"
                value={form.firstName}
                onChange={handleChange}
            />

            <input
                name="lastName"
                className="form-control mb-2"
                placeholder="Last Name"
                value={form.lastName}
                onChange={handleChange}
            />

            <input
                name="phoneNumber"
                className="form-control mb-2"
                placeholder="Phone Number"
                value={form.phoneNumber}
                onChange={handleChange}
            />

            <input
                name="address"
                className="form-control mb-2"
                placeholder="Address"
                value={form.address}
                onChange={handleChange}
            />

            <label>Status</label>
            <select
                name="status"
                className="form-control mb-2"
                value={form.status}
                onChange={handleChange}
            >
                <option value={1}>Active</option>
                <option value={2}>Inactive</option>
                <option value={3}>ChangePassword</option>
            </select>

            <div className="form-check mb-2">
                <input
                    type="checkbox"
                    className="form-check-input"
                    name="isAdmin"
                    checked={form.isAdmin}
                    onChange={handleChange}
                />
                <label className="form-check-label">Admin</label>
            </div>

            <div className="d-flex gap-2">
                <button className="btn btn-primary">Update User</button>
                <button
                    type="button"
                    className="btn btn-secondary"
                    onClick={onCancel}
                >
                    Cancel
                </button>
                <button
                    type="button"
                    className="btn btn-outline-secondary"
                    onClick={onBack}
                >
                    Back
                </button>
            </div>
        </form>
    );
}
