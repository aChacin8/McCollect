import { api } from "../api/api";

export const registerUser = async (data) => {
    await api.post("/users/register", data);
};

export const registerAdmin = async (token, data) => {
    await api.post("/admin/register", data, {
        headers: { Authorization: `Bearer ${token}` },
    });
};

export const login = async (data) => {
    const res = await api.post("/users/login", data);
    return res.data.token;
};

export const updateMe = async (token, data) => {
    await api.patch("/users/update/me", data, {
        headers: { Authorization: `Bearer ${token}` },
    });
};

export const getMe = async (token) => {
    const res = await api.get("/users/me", {
        headers: { Authorization: `Bearer ${token}` },
    });
    return res.data;
};
