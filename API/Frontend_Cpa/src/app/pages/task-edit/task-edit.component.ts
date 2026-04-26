import { HttpErrorResponse, HttpEventType } from '@angular/common/http';
import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MatMenuTrigger } from '@angular/material/menu';
import { ActivatedRoute } from '@angular/router';
import { AuthenticationService, TaskService } from 'src/app/_core/services';

@Component({
  selector: 'app-task-edit',
  templateUrl: './task-edit.component.html',
  styleUrls: ['./task-edit.component.scss']
})
export class TaskEditComponent implements OnInit {

  currTaskId;
  taskDiscussion = {} as any;
  comment;
  currUser;

  file; // Variable to store file
  fileComment;

  fileProp = {
    fileAsBase: '',
    fileName: '',
    fileType: ''
  };

  formData = new FormData();
  progressbar:number=0;
  msgUpload;

  @ViewChild("fileInput", { static: false }) fileInput: ElementRef;
  @ViewChild(MatMenuTrigger) menuTrigger: MatMenuTrigger | undefined;

  constructor(
    private route: ActivatedRoute,
    private taskService: TaskService,
    private authenticationService: AuthenticationService,
  ) {

  }

  ngOnInit(): void {

    this.authenticationService.currentUser
      .subscribe(item => {
        this.currUser = item;
      })

    // Get task id from route
    this.route.params.subscribe(params => {
      this.currTaskId = +params['taskId'] //log the value of id
      this.getTaskChild();
    })

  }

  getTaskChild() {
    this.taskService.getTaskDiscussion(this.currTaskId)
      .subscribe(item => {
        this.taskDiscussion = item;
      })
  }

  // addDiscussion() {
  //   // Get currentTaskId
  //   let comment = {
  //     taskId: this.currTaskId,
  //     body: this.comment,
  //     userId: this.currUser.userId
  //   };

  //   // this.taskService.addDiscussion(comment)
  //   //   .subscribe(item => {
  //   //     this.comment = '';
  //   //     this.getTaskChild();
  //   //   })
  // }




  onChange(files:any) {
    
    if(files.length===0){
      return;
    }
    
    this.formData = new FormData();
    let filecollection : File[] =files;

    Array.from(filecollection).map((file,index)=>{
      this.formData.append('file' + index, file, file.name)
    }); 
  }

  addDiscussion() {

    this.formData.append('taskId', this.currTaskId)
    this.formData.append('userId', this.currUser.userId)
    this.formData.append('body', this.comment)

    // let file = {
    //   fileAsBase: this.fileProp.fileAsBase,
    //   fileName: this.file.name,
    //   fileType: this.fileProp.fileType,
    //   taskId: this.currTaskId
    // };

    this.taskService.addDiscussionAndFile(this.formData)
     .subscribe({
        next:(event)=>{
          if(event.type === HttpEventType.UploadProgress)
          {  
          if(event?.loaded && event?.total)
            {
          this.progressbar = Math.round(100 * event.loaded / event.total)
            }
          }
          else if (event.type === HttpEventType.Response){
          this.msgUpload = 'נשלח בהצלחה';
          // this.UploadCompleted.emit(event.body);
        }
        },
        error: (err:HttpErrorResponse)=> console.log(err)
      });

    // this.taskService.addDiscussionAndFile(this.formData)
    //   .subscribe(item => {
    //     this.resetSelectedFile()
    //     this.getTaskChild();
    //   })
  }


  getFiles(fileId) {
    this.taskService.getFileBuId(fileId);
  }


  resetSelectedFile() {
    this.file = null;
    this.fileProp = {} as any;
    this.fileInput.nativeElement.value = "";
  }
}
