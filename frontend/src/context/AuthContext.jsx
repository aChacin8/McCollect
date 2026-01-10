import { createContext, useContext } from "react";

export const AuthContext = createContext({
    token: null,
    setToken: () => {},
    user: null,
    setUser: () => {},
});


export function useAuth() {
    return useContext(AuthContext);
}
