import { useState } from "react";
import { api } from "../api/api";

export default function RegisterForm() {
    const [form, setForm] = useState({
        firstName: "",
        lastName: "",
        email: "",
        password: "",
        phoneNumber: "",
        address: "",
    });

    function handleChange(e) {
        setForm({ ...form, [e.target.name]: e.target.value });
    }

    async function submit(e) {
        e.preventDefault();

        await api.post("/users/register", {
            ...form
        });

        alert("User registered");
    }

    return (
        <form onSubmit={submit} className="card card-body mt-3">
            <input name="firstName" className="form-control mb-2" placeholder="First Name" onChange={handleChange} />
            <input name="lastName" className="form-control mb-2" placeholder="Last Name" onChange={handleChange} />
            <input name="email" type="email" className="form-control mb-2" placeholder="Email" onChange={handleChange} />
            <input name="password" type="password" className="form-control mb-2" placeholder="Password" onChange={handleChange} />
            <input name="phoneNumber" className="form-control mb-2" placeholder="Phone" onChange={handleChange} />
            <input name="address" className="form-control mb-2" placeholder="Address" onChange={handleChange} />

            <button className="btn btn-primary">Register</button>
        </form>
    );
}
