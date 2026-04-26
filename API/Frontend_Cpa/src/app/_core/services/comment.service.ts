import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from './_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from './client/client.service';
import { ClientCommentRes }  from '../models';

@Injectable({
    providedIn: 'root',
})
export class CommentService {

    private commentApi = 'comment/';

    constructor(
        private http: ApiService,
        private utilService: UtilService,
        private clientService: ClientService,
    ) {
    }

    getCommentByClientCommentType(commentType: number): Observable<ClientCommentRes[]> {
        let obj = {
            clientId: this.clientService.currentClient.clientId,
            commentType: commentType,
        };

        return this.http.get(`${this.commentApi}client?clientId=${obj.clientId}&commentType=${obj.commentType}`);
    }
}