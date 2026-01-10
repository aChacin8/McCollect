import LoginForm from "../components/LoginForm";

export default function Login({ onLogin, onRegister }) {
    return (
        <div className="container mt-5">
            <LoginForm onLogin={onLogin} />
            <p className="mt-3">
                Don't have an account?{" "}
                <button className="btn btn-link" onClick={onRegister}>
                    Register
                </button>
            </p>
        </div>
    );
}
