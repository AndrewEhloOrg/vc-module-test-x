// Call this to register your module to main application
var moduleName = 'VirtoCommerce.TestX';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestXState', {
                    url: '/test-x',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'VirtoCommerce.TestX.helloWorldController',
                                template: 'Modules/$(VirtoCommerce.TestX)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-x',
                icon: 'fa fa-cube',
                title: 'TestX',
                priority: 100,
                action: function () { $state.go('workspace.TestXState'); },
                permission: 'test-x:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
