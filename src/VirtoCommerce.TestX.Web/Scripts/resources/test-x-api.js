angular.module('VirtoCommerce.TestX')
    .factory('VirtoCommerce.TestX.webApi', ['$resource', function ($resource) {
        return $resource('api/test-x');
    }]);
