export interface ClientCommentRes {
    exposedCommentId: string; // GUIDs are typically represented as strings in TypeScript
    commentTypeId: number;
    comment: string;
    isPinToTop: boolean;
    createdAt: Date;
    updateAt?: Date; // Optional because it's nullable in the C# class
    createdBy: string;
    updateBy: string;
}