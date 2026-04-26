import { Injectable } from '@angular/core';

import { ROUTE_PATH } from '../../consts';
import { ApiService } from '../_api.service';
import { Observable } from 'rxjs';
import { UtilService } from '../_util.service';
import { HttpResponse } from '@angular/common/http';

@Injectable({
    providedIn: 'root',
})
export class OfficeFileService {

    private route = ROUTE_PATH;

    private officeFilesAPI = this.route.officeFile

    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {

    }
    // Client file
    uploadFile(file): Observable<any> {
        return this.http.post(`${this.officeFilesAPI}`, file)
    }

    downloadFileById(officeFileId) {
        return this.http.getFile(`${this.officeFilesAPI}/${officeFileId}`)
            .subscribe((item: HttpResponse<Blob>) => {
                this.utilService.downloadFile(item)
            })
    }

    getFileNames() {
        return this.http.get(`${this.officeFilesAPI}`);
    }

    deleteFile(officeFileId) {
        return this.http.delete(`${this.officeFilesAPI}/${officeFileId}`);
    }
}