export interface CommentsRes {
    clientMontlyReportCommentId: number;
    comment: string;
    insertedDateTime: string;
    updateDateTime: string;
    updateByUser: string;
    insertedByUser: string;
    isEdit?: boolean
    isPinToTop: boolean,
    files: FileRes[]
    showCommentInput?: boolean
    childComments?: any[]
}

interface FileRes {
    fileId: number;
    fileName: string;
}
