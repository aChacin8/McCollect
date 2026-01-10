import { useState } from "react";
import { registerUser } from "../services/auth.js"; 

export default function UserRegisterForm({ onBack }) {
    const [form, setForm] = useState({
        firstName: "",
        lastName: "",
        email: "",
        password: "",
        phoneNumber: "",
        address: "",
        workStartTime: "",
        workEndTime: "",
        status: 1,
        isAdmin: false, 
    });

    const [loading, setLoading] = useState(false);

    function handleChange(e) {
        const { name, value } = e.target;
        setForm(prev => ({
            ...prev,
            [name]: value,
        }));
    }

    async function submit(e) {
        e.preventDefault();
        setLoading(true);

        try {
            await registerUser(form);
            alert("User created successfully");

            setForm({
                firstName: "",
                lastName: "",
                email: "",
                password: "",
                phoneNumber: "",
                address: "",
                workStartTime: "",
                workEndTime: "",
                status: 1,
                isAdmin: false,
            });
        } catch (err) {
            console.error(err);
            alert("Error creating user: " + (err.response?.data?.message || err.message));
        } finally {
            setLoading(false);
        }
    }

    return (
        <form onSubmit={submit} className="card card-body mt-3">
            <h4>Create User</h4>
            <input name="firstName" className="form-control mb-2" placeholder="First Name" value={form.firstName} onChange={handleChange} required />
            <input name="lastName" className="form-control mb-2" placeholder="Last Name" value={form.lastName} onChange={handleChange} required />
            <input name="email" type="email" className="form-control mb-2" placeholder="Email" value={form.email} onChange={handleChange} required />
            <input name="password" type="password" className="form-control mb-2" placeholder="Password" value={form.password} onChange={handleChange} required />
            <input name="phoneNumber" className="form-control mb-2" placeholder="Phone" value={form.phoneNumber} onChange={handleChange} />
            <input name="address" className="form-control mb-2" placeholder="Address" value={form.address} onChange={handleChange} />

            <label>Work Start</label>
            <input type="time" name="workStartTime" className="form-control mb-2" value={form.workStartTime} onChange={handleChange} />
            <label>Work End</label>
            <input type="time" name="workEndTime" className="form-control mb-2" value={form.workEndTime} onChange={handleChange} />

            <select name="status" className="form-control mb-2" value={form.status} onChange={handleChange}>
                <option value={1}>Active</option>
                <option value={2}>Inactive</option>
            </select>

            <button className="btn btn-primary" type="submit" disabled={loading}>
                {loading ? "Creating..." : "Create User"}
            </button>
            {onBack && <button type="button" className="btn btn-secondary ms-2" onClick={onBack}>Back</button>}
        </form>
    );
}
