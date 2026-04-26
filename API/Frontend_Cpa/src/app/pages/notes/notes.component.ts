
import { Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CheckboxRes, NoteRes, } from 'src/app/_core/models';
import { ApiService, ClientService, GlobalService, UserService } from 'src/app/_core/services';

@Component({
  selector: 'app-notes',
  templateUrl: './notes.component.html',
  styleUrls: ['./notes.component.scss']
})
export class NotesComponent implements OnInit {

  notes: NoteRes[] = [];

  newCheckboxText = ''

  selectedNoteTypeId

  // List
  clients = [];
  users = [];
  generalTask = [];

  noteForm: FormGroup;

  constructor(
    private apiService: ApiService,
    private clientService: ClientService,
    private userService: UserService,
    private globalService: GlobalService,
    private fb: FormBuilder
  ) { }


  ngOnInit(): void {
    this.loadNotes();

    this.noteForm = this.fb.group({
      title: ['', Validators.required],
      body: [''],
      clientId: [null],
      userId: [null],
      generalTaskId: [null],
      isPinned: [false],
      isCheckbox: [false],
      dueDate: [''],
      checkboxes: this.fb.array([])  // FormArray for dynamic checkboxes
    });

    this.clientService.getUserKeyValue()
      .subscribe(item => {
        this.clients = item;
      })
    this.userService.getUserKeyValue()
      .subscribe(item => {
        this.users = item;
      })
    this.globalService.getTTable('GeneralTask')
      .subscribe(item => {
        this.generalTask = item;
      })
  }

  get checkboxes(): FormArray {
    return this.noteForm.get('checkboxes') as FormArray;
  }

  togglePin(): void {
    const currentValue = this.noteForm.get('isPinned').value;
    this.noteForm.patchValue({
      isPinned: !currentValue
    });
  }

  loadNotes(): void {
    this.apiService.get('notes').subscribe(notes => this.notes = notes);
  }

  onSubmit() {

  }

  // note
  saveNote() {
    this.apiService.post('notes', this.noteForm.value)
      .subscribe(item => {
        this.loadNotes();
      })
    // Here you would typically save the newNote object to your database or service
    // For demo purposes, just showing a snackbar notification
    // this.snackBar.open('Note saved successfully!', 'Close', {
    //   duration: 3000
    // });

    // Optionally navigate back to the note list view
    // this.router.navigate(['/notes']);
  }

  cancel() {
    // Navigate back to the note list view without saving
    // this.router.navigate(['/notes']);
  }



  onTextAreaBlur(note: NoteRes, event: any): void {
    const newText = event.target.value;
    if (newText !== note.body) {

      note.body = newText;
      // Update the note's body in the database
      this.updateNoteBody(note.noteId, note);
    }
  }
  addCheckboxInExistNote(noteId: number, event: any): void {
    const newValue = event.target.value.trim();
    if (newValue) {
      let newCheckbox = {
        noteId: noteId,
        body: newValue
      };

      this.apiService.post('notes/checkbox', newCheckbox)
        .subscribe(_ => this.loadNotes())
    }
  }


  addCheckbox(text: string): void {
    if (text) {
      this.checkboxes.push(this.fb.control(text));
      this.newCheckboxText = ''
    }
  }


  // addCheckbox(): void {
  //   if (text) {
  //     this.checkboxes.push(this.fb.control(text));
  //   }


  //   if (this.newItemText.trim() === '') {
  //     return; // Don't add empty items
  //   }
  //   const newItem = {
  //     noteTodoId: listItewm.noteId,
  //     itemContent: this.newItemText,
  //   };

  //   // create call
  //   this.apiService.post(`note/todo-item`, newItem)
  //     .subscribe(item => {
  //       this.loadNotes();
  //       this.newItemText = ''; // Clear the input field after adding
  //     })
  // }


  // Checkbox
  toggleCheckbox(item: CheckboxRes): void {
    item.isDone = !item.isDone;
    this.updateCheckbox(item.noteCheckboxId, item);
  }

  removeCheckbox(index: number): void {
    this.checkboxes.removeAt(index);
  }

  updateCheckbox(checkboxId: number, checkbox: CheckboxRes) {
    this.apiService.put('notes/checkbox/' + checkboxId, checkbox)
      .subscribe(item => { this.loadNotes() })
  }

  onCheckboxTextAreaBlur(checkbox: CheckboxRes, event: any): void {
    const newText = event.target.value;
    if (newText !== checkbox.body) {

      checkbox.body = newText;
      // Update the note's body in the database
      this.updateCheckbox(checkbox.noteCheckboxId, checkbox);
    }
  }
  // Update title, userId, clientId
  onUpdateNote(note: NoteRes){
    let update = {
      clientId: note.clientId,
      userId: note.userId,
      isPinned: note.isPinned
    };

  }


  updateNoteBody(noteId: number, note: NoteRes): void {
    this.apiService.put('notes/' + noteId, note).subscribe(response => {
      this.loadNotes()
    }, error => {
      console.error('Error updating note', error);
    });

    // For now, let's just log the changes
  }
}
