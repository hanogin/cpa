import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from './_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from './client/client.service';

@Injectable({
    providedIn: 'root',
})
export class TaskService {

    private tasksAPI = 'tasks/';
    private discussionAPI = 'TaskDiscussion/';


    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {

    }

    getAll() {
        return this.http.get(`${this.tasksAPI}`,)
    }

    create() {

    }

    update() {

    }

    delete(clientBankId) {
        return this.http.delete(`${this.tasksAPI}${clientBankId}`,)
    }


    // chat task

    getTaskDiscussion(taskId: number): Observable<any> {
        return this.http.get(`${this.discussionAPI}task/${taskId}`)
    }

    addDiscussionAndFile(formData: FormData): Observable<any> {
        return this.http.postFile(`${this.discussionAPI}`, formData)
    }

    getFileBuId(fileId) {
        return this.http.getFile(`${this.discussionAPI}file/${fileId}`)
            .subscribe((item: HttpResponse<Blob>) => {
                this.utilService.downloadFile(item)
            })
    }

     // Client file
     uploadFile(formData: FormData): Observable<any> {
        return this.http.post(`${this.discussionAPI}file`, formData)
    }
}