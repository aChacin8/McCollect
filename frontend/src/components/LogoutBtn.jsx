import { useAuth } from "../context/AuthContext";

export default function LogoutBtn() {
    const { logout } = useAuth();

    return (
        <button
            className="btn btn-outline-danger"
            onClick={logout}
        >
            Logout
        </button>
    );
}
