import RegisterForm from "../components/RegisterForm";

export default function RegisterPage({ onBack }) {
  return (
    <div className="container mt-4">
      <button className="btn btn-link" onClick={onBack}>
        ← Back to login
      </button>

      <h3>User Registration</h3>
      <RegisterForm />
    </div>
  );
}
