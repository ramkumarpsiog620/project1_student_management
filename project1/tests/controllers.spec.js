
describe('LoginController', function () {

    var controller, api, session, root, q, location;

    beforeEach(angular.mock.module('academicPortal'));

    beforeEach(angular.mock.inject(function (
        $controller,
        Api,
        Session,
        $rootScope,
        $q,
        $location,
        $templateCache
    ) {
        controller = $controller;
        api = Api;
        session = Session;
        root = $rootScope;
        q = $q;
        location = $location;

        // Mock HTML templates to avoid HTTP requests
        $templateCache.put('views/dashboard.html', '<div></div>');
        $templateCache.put('views/login.html', '<div></div>');
        $templateCache.put('views/register.html', '<div></div>');
        $templateCache.put('views/records.html', '<div></div>');
        $templateCache.put('views/directory.html', '<div></div>');

        session.clear();
    }));

    afterEach(function () {
        session.clear();
    });

    it('saves session and navigates on success', function () {

        var payload = btoa(JSON.stringify({
            exp: Math.floor(Date.now() / 1000) + 3600
        }));

        var user = {
            designation: 'Teacher',
            token: 'eyJhbGciOiJIUzI1NiJ9.' + payload + '.mock'
        };

        spyOn(api, 'login').and.returnValue(q.when(user));

        spyOn(location, 'path').and.callThrough();

        var vm = controller('LoginController');

        vm.submit();

        root.$digest();

        expect(session.user).toEqual(user);

        expect(location.path)
            .toHaveBeenCalledWith('/dashboard');

        expect(vm.busy).toBeFalse();
    });

    it('displays login failure', function () {

        spyOn(api, 'login').and.returnValue(
            q.reject({ status: 401, data: {} })
        );

        var vm = controller('LoginController');

        vm.submit();

        root.$digest();

        expect(vm.error).toBe(
            'Invalid credentials or expired session.'
        );

        expect(session.user).toBeNull();

        expect(vm.busy).toBeFalse();
    });

});
