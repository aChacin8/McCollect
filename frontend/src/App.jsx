import { useState } from "react";
import { useAuth } from "./context/AuthContext";

import Login from "./pages/Login";
import UserDashboard from "./pages/UserDashboard";
import AdminDashboard from "./pages/AdminDashboard";
import UpdateUserForm from "./components/UpdateUserForm";
import RegisterForm from "./components/RegisterForm";
import AdminRegisterForm from "./components/AdminRegisterForm";

export default function App() {
    const { user, loading } = useAuth();
    const [view, setView] = useState("login");

    if (loading) return <p>Loading...</p>;

    if (!user) {
        if (view === "register") {
            return (
                <RegisterForm
                    onSuccess={() => setView("login")}
                    onBack={() => setView("login")}
                />
            );
        }

        return <Login onRegister={() => setView("register")} />;
    }

    if (view === "edit-profile") {
        return (
            <UpdateUserForm
                onCancel={() => setView("profile")}
                onSuccess={() => setView("profile")}
            />
        );
    }

    if (user.isAdmin) {
        if (view === "register-admin") {
            return (
                <AdminRegisterForm
                    onBack={() => setView("admin")}
                />
            );
        }

        return (
            <AdminDashboard
                onRegisterAdmin={() => setView("register-admin")}
            />
        );
    }

    return (
        <UserDashboard
            onEditProfile={() => setView("edit-profile")}
        />
    );
}
