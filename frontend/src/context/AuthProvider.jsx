import { useState, useEffect } from "react";
import { AuthContext } from "./AuthContext";
import { getMe } from "../services/auth";

export default function AuthProvider({ children }) {
    const [token, setToken] = useState(null);
    const [user, setUser] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        if (!token) {
            // eslint-disable-next-line react-hooks/set-state-in-effect
            setLoading(false);
            return;
        }

        getMe(token)
            .then(res => {
                setUser(res);
            })
            .catch(() => {
                setUser(null);
                setToken(null);
            })
            .finally(() => setLoading(false));
    }, [token]);

    const logout = () => {
    console.log("LOGOUT");
    setUser(null);
    setToken(null);
    localStorage.removeItem("token");
};

    return (
        <AuthContext.Provider value={{ token, setToken, user, setUser, loading, logout }}>
            {children}
        </AuthContext.Provider>
    );
}
