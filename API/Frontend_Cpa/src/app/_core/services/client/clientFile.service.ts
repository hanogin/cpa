import { Injectable } from '@angular/core';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from '../_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ClientService } from './client.service';

@Injectable({
    providedIn: 'root',
})
export class ClientFileService {

    private clientFileAPI = 'clientFile/';


    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {

    }


    // Client file
    uploadFile(file): Observable<any> {
        return this.http.post(`${this.clientFileAPI}`, file)
    }

    downloadFileById(clientFileId) {
        return this.http.getFile(`${this.clientFileAPI}file/${clientFileId}`)
            .subscribe((item: HttpResponse<Blob>) => {
                this.utilService.downloadFile(item)
            })
    }

    getFileNamesByClientId(clientId) {
        return this.http.get(`${this.clientFileAPI}client/${clientId}`);
    }

    deleteFile(clientFileId) {
        return this.http.delete(`${this.clientFileAPI}${clientFileId}`);
    }
}