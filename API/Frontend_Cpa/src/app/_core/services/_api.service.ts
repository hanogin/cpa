import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { IsAvoidAppJsonHeader } from '../helpers';

@Injectable({
    providedIn: 'root',
})
export class ApiService {
    constructor(
        private http: HttpClient,
    ) { }

    private formatErrors(error: any) {
        return throwError(error);
    }

    get(path: string, params: HttpParams = new HttpParams()): Observable<any> {
        return this.http.get(`${environment.apiUrl}${path}`, { params })
            .pipe(catchError(this.formatErrors));
    }

    put(path: string, body: Object = {}): Observable<any> {
        return this.http.put(
            `${environment.apiUrl}${path}`, body
        ).pipe(catchError(this.formatErrors));
    }

    post(path: string, body: Object = {}): Observable<any> {
        return this.http.post(
            `${environment.apiUrl}${path}`, body
        ).pipe(catchError(this.formatErrors));
    }

    postFile(path: string, body: Object = {}): Observable<any> {
        return this.http.post(
            `${environment.apiUrl}${path}`, body, { responseType: 'text', reportProgress: true, observe: 'events',     context: new HttpContext().set(IsAvoidAppJsonHeader, true),
        }
        ).pipe(catchError(this.formatErrors));
    }

    delete(path: string): Observable<any> {
        return this.http.delete(
            `${environment.apiUrl}${path}`
        ).pipe(catchError(this.formatErrors));
    }

    getFile(path: string)  : Observable<any>{
        return this.http.get(`${environment.apiUrl}${path}`, { responseType: 'blob' as 'json',  observe: 'response'  })
    }

    postGeneric(obj: any = {}, storedProcedure: string): Observable<any> {
        // Build data
        let body = this.buildData(obj, storedProcedure);

        return this.http.post(`${environment.apiUrl}GenericSP`, JSON.stringify(body));
    }

    // Generic func to build data
    private buildData(obj: any, storedProcedure: string) {

        let params = [];

        for (const key in obj) {

            const element = obj[key];

            let p: any = {
                ParameterName: key,
                Value: element,

            }

            if (!key.toLocaleLowerCase().includes("id")) {
                p.DbType = 'string'
            }



            params.push(p);
        }

        let result = {
            Params: params
        };

        // return result;
        return {
            storedProcedure: storedProcedure,
            params: params
        };
    }
}
