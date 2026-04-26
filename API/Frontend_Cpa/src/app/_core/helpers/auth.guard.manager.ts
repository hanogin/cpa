import { Injectable } from '@angular/core';
import { Router, CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';
import { UserRole } from '../enum';
import { AuthenticationService } from '../services';


@Injectable({ providedIn: 'root' })
export class AuthGuardManager implements CanActivate {
    constructor(
        private router: Router,
        private authenticationService: AuthenticationService
    ) { }

    canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot) {
        const currentUser = this.authenticationService.currentUserValue;
        
        if (currentUser.userRoleId !== UserRole.Instructor) {
            // logged in so return true
            return true;
        }else{
            this.router.navigate(['/pages/group-presence'], { queryParams: { returnUrl: state.url } });
        }

        // not logged in so redirect to login page with the return url
        // this.router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
        // return false;
    }
}