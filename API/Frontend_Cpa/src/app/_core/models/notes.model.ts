export interface NoteRes {
  noteId
  title: string;
  body: string;
  clientId?: number;
  userFull: string;
  clientFull: string;
  generalTaskId?: number;
  isPinned: boolean;
  isCheckbox: boolean;
  userId: number;
  dueDate: Date;
  createdAt?: Date;
  updatedAt?: Date;
  createdBy: string;
  updatedBy?: string;
  checkboxes?: CheckboxRes[]
  isEditMode?: boolean
}




export interface CheckboxRes {
  noteCheckboxId: number;
  noteId: number;
  body: string;
  isDone: boolean;
}


export interface NoteCreate {
  title: string;
  body: string;
  clientId?: number;
  generalTaskId?: number;
  isPinned: boolean;
  isCheckbox: boolean;
  dueDate: Date;
  checkbox: string[]
}