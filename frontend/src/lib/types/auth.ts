export type UserRole =
	| 'SuperAdmin'
	| 'ContentEditor'
	| 'LocationManager'
	| 'Viewer';

export interface AuthUser {
	id: string;
	email: string;
	role: UserRole;
	punchhUserId: string | null;
}

export interface JwtPayload {
	sub: string;
	email: string;
	role: UserRole;
	punchhUserId: string | null;
	exp: number;
	iss: string;
	aud: string;
}
