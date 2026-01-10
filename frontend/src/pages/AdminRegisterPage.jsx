import AdminRegisterForm from "../components/AdminRegisterForm";

export default function AdminRegisterPage({ onBack }) {
    return (
        <div className="container mt-4">
            <button className="btn btn-link" onClick={onBack}>
                ← Back
            </button>

            <h3>Admin Registration</h3>
            <AdminRegisterForm />
        </div>
    );
}
