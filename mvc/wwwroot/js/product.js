var productDataTable;

$(document).ready(function () {
    loadDataTable('')
    $('#btnSearch').on('click', function () {
        var query = $('#searchProductInput').val().trim();
        loadDataTable(query);
    });

    // Optional: trigger search on Enter key
    $('#searchProductInput').on('keypress', function (e) {
        if (e.key === 'Enter') {
            var query = $(this).val().trim();
            loadDataTable(query);
        }
    });
}) 

function loadDataTable(query) {

    if ($.fn.DataTable.isDataTable('#meong')) {
        $('#meong').DataTable().destroy();
        $('#meong').empty();
    }

    productDataTable = $('#meong').DataTable({
        ajax: function (requestData, callback) {

            var token = localStorage.getItem("token");
            var encodedQuery = encodeURIComponent(query || '');

            $.ajax({
                url: 'https://localhost:7145/api/product?query=' + encodedQuery,
                type: 'GET',
                headers: {
                    Authorization: "Bearer " + token
                },
                success: function (response) {
                    callback({
                        data: response
                    });
                },
                error: function (xhr) {
                    if (xhr.status === 401) {

                        $('#meong_wrapper').html('<p class="text-danger">Unauthorized</p>');

                    } else {

                        $('#meong_wrapper').html('<p class="text-danger">Error loading data</p>');

                    }
                }
            });
        },
        columns: [
            { data: 'productName' },
            { data: 'unitPrice', render: data => '$' + data.toFixed(2) },
            { data: 'category.categoryName' }
        ]
    });
}


//function loadDataTable(query) {
//    var url = 'https://localhost:7145/api/product?query=' + encodeURIComponent(query);
//    if (productDataTable) {
//        productDataTable.ajax.url(url).load();
//        return;
//    }

//    productDataTable = $('#meong').DataTable({
//         ajax: {
//            url: url,
//            headers: {
//                Authorization: "Bearer " + token
//            },
//            dataSrc: ''  // if your API returns a plain array; remove if it returns { data: [] }
//        },
//        columns: [
//            { data: 'productName' },
//            { data: 'unitPrice', render: data => '$' + data.toFixed(2) },
//            { data: 'category.categoryName' }
//        ]
//    });
    
//}
           
