import { useState } from "react";
import { useMutation } from "@tanstack/react-query";
import { adminUpdateUser } from "../services/admin";
import { useAuth } from "../context/AuthContext";

export default function UpdateUserForm({ onSuccess, onCancel }) {
    const { token } = useAuth();

    const [form, setForm] = useState({
        userId: "",
        firstName: "",
        lastName: "",
        phoneNumber: "",
        address: "",
        newPassword: "",
    });

    const mutation = useMutation({
        mutationFn: (data) => adminUpdateUser(token, data),
        onSuccess: () => {
            alert("User updated successfully");
            onSuccess();
        },
        onError: (err) => {
            if (err.response?.data?.message?.includes("ChangePassword")) {
                alert("This user must change their password themselves");
            } else {
                alert("Error updating user");
            }
            console.error(err);
        },
    });

    function handleChange(e) {
        const { name, value } = e.target;
        setForm({ ...form, [name]: value });
    }

    function submit(e) {
        e.preventDefault();
        if (!form.userId) return alert("User ID is required");
        mutation.mutate(form);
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
                placeholder="Phone"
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
            <input
                name="newPassword"
                type="password"
                className="form-control mb-2"
                placeholder="New Password (optional)"
                value={form.newPassword}
                onChange={handleChange}
            />
            <div className="d-flex gap-2">
                <button className="btn btn-primary">Update User</button>
                <button type="button" className="btn btn-secondary" onClick={onCancel}>
                    Cancel
                </button>
            </div>
        </form>
    );
}
