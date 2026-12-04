describe('RecordsController and actual records template',function(){
 var controller,api,session,root,q,compile,scope,element,template;
 beforeAll(function(done){var xhr=new XMLHttpRequest();xhr.open('GET','/base/wwwroot/views/records.html');xhr.onload=function(){if(xhr.status===200){template=xhr.responseText;done();}else{done.fail('Cannot load records template');}};xhr.onerror=function(){done.fail('Cannot load records template');};xhr.send();});
 beforeEach(angular.mock.module('academicPortal'));
 beforeEach(angular.mock.inject(function($controller,Api,Session,$rootScope,$q,$compile){controller=$controller;api=Api;session=Session;root=$rootScope;q=$q;compile=$compile;session.clear();root.$on('$routeChangeStart',function(e){e.preventDefault();});spyOn(api,'records').and.returnValue(q.when([{recordId:1,studentName:'Arun',subjectName:'Digital Electronics',marks:85}]));spyOn(api,'subjects').and.returnValue(q.when([]));spyOn(api,'students').and.returnValue(q.when([]));}));
 afterEach(function(){if(scope)scope.$destroy();if(element)element.remove();session.clear();});
 function render(role){session.user={designation:role};scope=root.$new();scope.vm=controller('RecordsController');element=compile('<div>'+template+'</div>')(scope);root.$digest();return Array.from(element[0].querySelectorAll('button')).map(function(b){return b.textContent.trim();});}
 it('shows teacher CRUD buttons',function(){var buttons=render('Teacher');expect(buttons).toContain('+ Add record');expect(buttons).toContain('Edit');expect(buttons).toContain('Delete');expect(api.students).toHaveBeenCalled();expect(api.records).toHaveBeenCalledWith(true);});
 it('hides CRUD buttons for student',function(){var buttons=render('Student');expect(buttons).not.toContain('+ Add record');expect(buttons).not.toContain('Edit');expect(buttons).not.toContain('Delete');expect(api.students).not.toHaveBeenCalled();expect(api.records).toHaveBeenCalledWith(false);});
});
