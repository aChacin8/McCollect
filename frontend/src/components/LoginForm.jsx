import { useState } from "react";
import { useMutation } from "@tanstack/react-query";
import { login } from "../services/auth.js";
import { useAuth } from "../context/AuthContext.jsx";

export default function LoginForm() {
    const { setToken } = useAuth(); 
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");

    const mutation = useMutation({
        mutationFn: () => login({ email, password }),
        onSuccess: (token) => {
            setToken(token); 
        },
    });
    
    return (
        <form
            onSubmit={(e) => {
                e.preventDefault();
                mutation.mutate();
            }}
        >
            <input
                className="form-control mb-2"
                placeholder="Email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
            />

            <input
                type="password"
                className="form-control mb-2"
                placeholder="Password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
            />

            <button className="btn btn-primary w-100" disabled={mutation.isPending}>
                {mutation.isPending ? "Logging in..." : "Login"}
            </button>
        </form>
    );
}
