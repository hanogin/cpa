import { Injectable } from '@angular/core';
import { ApiService } from './_api.service';
import { Observable } from 'rxjs';

import { map } from 'rxjs/operators';
import { UtilService } from './_util.service';
import { BehaviorSubject } from 'rxjs';
import { HttpResponse } from '@angular/common/http';

@Injectable({
    providedIn: 'root',
})
export class UserService {

    private usersApi = 'users/';

    constructor(
        private http: ApiService,
        private utilService: UtilService,
    ) {
    }

    getAll(): Observable<any[]> {
        return this.http.get(this.usersApi)
    }

    getUserKeyValue(): Observable<any[]> {
        return this.http.get(this.usersApi)
            .pipe(
                map(item => item.map(curr => {
                    curr['value'] = curr.userId;
                    curr['label'] = curr.lastName + ' ' + curr.firstName;

                    return curr;
                }))
            )
    }

    delete(id) {
        return this.http.delete(`${this.usersApi}${id}`,)
    }
}