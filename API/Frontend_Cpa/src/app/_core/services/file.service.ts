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
export class FileService {

    private fileAPI = 'files/';


    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {

    }


    getFileById(fileId) {
        return this.http.getFile(`${this.fileAPI}${fileId}`,)
            .subscribe((item: HttpResponse<Blob>) => {
                this.utilService.downloadFile(item)
            })
    }

    create() {

    }

    update() {

    }

    delete(clientBankId) {
        return this.http.delete(`${this.fileAPI}${clientBankId}`,)
    }
}