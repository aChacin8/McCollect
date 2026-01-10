import { useState } from "react";
import LogoutBtn from "../components/LogoutBtn";
import AdminRegisterForm from "../components/AdminRegisterForm";
import UserRegisterForm from "../components/UserRegisterForm";
import AdminUpdateUserForm from "../components/AdminUpdateUserForm";
import DeactivateUsersForm from "../components/DeactivateUsersForm";
import DownloadPdfButton from "../components/DownloadPdfBtn";

export default function AdminDashboard() {
    const [view, setView] = useState("dashboard"); 

    const renderView = () => {
        switch (view) {
            case "register-admin":
                return <AdminRegisterForm onBack={() => setView("dashboard")} />;
            case "register-user":
                return <UserRegisterForm onBack={() => setView("dashboard")} />;
            case "update-user":
                return <AdminUpdateUserForm onBack={() => setView("dashboard")} />;
            case "deactivate-users":
                return <DeactivateUsersForm onBack={() => setView("dashboard")} />;
            default:
                return (
                    <div className="d-flex flex-column gap-2">
                        <div>
                            <button
                                className="btn btn-outline-primary me-2"
                                onClick={() => setView("register-admin")}
                            >
                                Register Admin
                            </button>
                            <button
                                className="btn btn-outline-success me-2"
                                onClick={() => setView("register-user")}
                            >
                                Register User
                            </button>
                        </div>

                        <div>
                            <button
                                className="btn btn-outline-warning me-2"
                                onClick={() => setView("update-user")}
                            >
                                Update User / Change Password
                            </button>
                            <button
                                className="btn btn-outline-danger me-2"
                                onClick={() => setView("deactivate-users")}
                            >
                                Deactivate Users
                            </button>
                        </div>

                        <DownloadPdfButton />
                    </div>
                );
        }
    };

    return (
        <div className="container mt-4">
            <div className="d-flex justify-content-between align-items-center mb-3">
                <h3>Admin Panel</h3>
                <LogoutBtn />
            </div>

            <div>{renderView()}</div>
        </div>
    );
}
