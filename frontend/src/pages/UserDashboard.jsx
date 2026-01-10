import LogoutBtn from "../components/LogoutBtn";
import { useAuth } from "../context/AuthContext";

export default function UserDashboard({ onEditProfile }) {
    const { user } = useAuth();

    return (
        <div className="container mt-4">
            <h3>User Panel</h3>

            <div className="card mt-3">
                <div className="card-body">
                    <h5>{user.firstName} {user.lastName}</h5>
                    <p><b>Email:</b> {user.email}</p>
                    <p><b>Phone:</b> {user.phoneNumber || "—"}</p>
                    <p><b>Address:</b> {user.address || "—"}</p>

                    <button
                        className="btn btn-primary mt-3"
                        onClick={onEditProfile}
                    >
                        Edit Profile
                    </button>
                </div>
            </div>
            <LogoutBtn />
        </div>
    );
}
