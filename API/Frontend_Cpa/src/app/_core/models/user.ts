import { UserRole } from "../enum";

export interface User {
    userId: number;
    username: string;
    firstName: string;
    lastName: string;
    userRoleId: UserRole;
    token: string;
}
