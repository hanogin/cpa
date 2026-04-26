import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse,
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthenticationService } from '../services';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {
  constructor(private authenticationService: AuthenticationService) {}

  intercept(
    request: HttpRequest<any>,
    next: HttpHandler
  ): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse, request:any ) => {

        let errorMsg = '';
        let req = request
    
        if  (error instanceof HttpErrorResponse) {
          errorMsg = `Error Code: ${error.status},  Message: ${error.error}`;

          console.log(errorMsg);
        }
        // else {
        //   console.log('This is server side error');
        //   errorMsg = `Error Code: ${error.status},  Message: ${error.message}`;
        // }
        // let err = `method: ${request.method} \nLine`
        // err += `url: ${request.url} \nLine`
        // err += `urlWithParams: ${request.urlWithParams} \nLine`
        // err += `body: ${request.body} \nLine`
        // err += errorMsg
   

        if (error.status === 401) {
          // auto logout if 401 response returned from api
          this.authenticationService.logout();
          location.reload();
        }

        return throwError(() => error);
      })
    );
  }
}
