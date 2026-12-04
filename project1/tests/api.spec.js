describe('Api service', function () {
  var api, http, root, session;
  beforeEach(angular.mock.module('academicPortal'));
  beforeEach(angular.mock.inject(function(Api,$httpBackend,$rootScope,Session,$route){
    api=Api; http=$httpBackend; root=$rootScope; session=Session; session.clear();
    // Prevent route navigation from requesting unrelated templates.
    spyOn($route,'reload').and.stub();
    root.$on('$routeChangeStart',function(e){e.preventDefault();});
  }));
  afterEach(function(){http.verifyNoOutstandingExpectation();http.verifyNoOutstandingRequest();session.clear();});
  it('returns login response',function(){var result;var input={email:'a@example.com',password:'Password123!'};http.expectPOST('/api/auth/login',input).respond(200,{token:'test',designation:'Student'});api.login(input).then(function(x){result=x;});http.flush();expect(result.designation).toBe('Student');});
  it('handles rejected login',function(){var error;http.expectPOST('/api/auth/login').respond(401,{});api.login({}).catch(function(r){error=api.error(r);});http.flush();expect(error).toBe('Invalid credentials or expired session.');});
  it('retrieves teacher records',function(){var result;http.expectGET('/api/records').respond(200,[{recordId:1,marks:85}]);api.records(true).then(function(x){result=x;});http.flush();expect(result[0].marks).toBe(85);});
  it('retrieves student records',function(){var result;http.expectGET('/api/records/my').respond(200,[]);api.records(false).then(function(x){result=x;});http.flush();expect(result).toEqual([]);});
  it('handles records failure',function(){var error;http.expectGET('/api/records').respond(403,{});api.records(true).catch(function(r){error=api.error(r);});http.flush();expect(error).toBe('You do not have permission.');});
  it('updates marks',function(){http.expectPUT('/api/records/4',{marks:95}).respond(204);api.update(4,95);http.flush();});
});
