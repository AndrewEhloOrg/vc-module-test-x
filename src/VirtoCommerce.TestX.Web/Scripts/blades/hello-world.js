angular.module('VirtoCommerce.TestX')
    .controller('VirtoCommerce.TestX.helloWorldController', ['$scope', 'VirtoCommerce.TestX.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestX';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestX.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
