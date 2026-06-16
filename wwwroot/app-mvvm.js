$(function () {
    function MasterViewModel() {
        var self = this;

        self.targetedCustomerId = ko.observable(null);
        self.customerName = ko.observable("");
        self.customerEmail = ko.observable("");
        self.customerAddress = ko.observable("");
        self.selectedDepartments = ko.observable("");
        self.popupVisible = ko.observable(false);
        self.popupInstance = null;
        self.editingCustomerId = null;


        self.departments = [
            { id: 1, name: "HR" },
            { id: 2, name: "IT" },
            { id: 3, name: "Sales" },
            { id: 4, name: "Finance" }
        ];

        self.selectedDepartments = ko.observableArray([]);

        self.isFormValid = ko.computed(function () {
            return self.customerName().trim() !== "" &&
                self.customerEmail().trim() !== "" &&
                self.customerAddress().trim() !== "";
        });

        var apiDataSource = new DevExpress.data.DataSource({
            load: function (loadOptions) {
                var d = $.Deferred();

                $.getJSON("/api/Customer").done(function (data) {
                    d.resolve(data);
                }).fail(function () {
                    d.reject("Data Loading Error");
                });

                return d.promise();
            },
            key: "id"
        });

        self.dropdownConfiguration = {
            dataSource: apiDataSource,
            valueExpr: "id",
            displayExpr: "name",
            value: self.targetedCustomerId,
            searchEnabled: true,
            placeholder: "Search list..."
        };

        self.gridConfiguration = {
            dataSource: apiDataSource,
            columns: [
                { dataField: "id", caption: "ID", width: 70 },
                { dataField: "name", caption: "Customer Name" },
                { dataField: "email", caption: "Email Address" },
                { dataField: "address", caption: "City/Address" },
                {
                    caption: "Departments",
                    dataField: "departmentNames"
                },
            {
            caption: "Actions",
                width: 150,
                    cellTemplate: function(container, options) {

                        $("<div>").dxButton({
                            icon: "edit",
                            hint: "Edit",
                            onClick: function () {
                                self.updateCustomer(options.data);
                            }
                        }).appendTo(container);

                        $("<div>").dxButton({
                            icon: "trash",
                            hint: "Delete",
                            onClick: function () {
                                self.deleteCustomer(options.data.id);
                            }
                        }).css("margin-left", "10px")
                            .appendTo(container);
                    }
        }
    ],

            paging: { pageSize: 5 },
            filterRow: { visible: true },
            sorting: { mode: "multiple" },
    /*        searchPanel: {visible: true },*/
            //editing: {
            //    //mode: row,
            //    allowAdding: true,
            //    allowUpdating: true,
            //    allowDeleting: true
            //},
        };

        self.popupOptions = {
            title: "Add Customer",
            width: 500,
            height: 350,
            showCloseButton: true,
            //bindingOptions: {
            //    visible: self.popupVisible
            //}
            //visible: self.popupVisible()
            onInitialized: function (e) {
                self.popupInstance = e.component;
            }
        };

        //self.showAddCustomerPopup = function () {

        //    //alert("Button Clicked");

        //    self.popupVisible(true);
        //};

        //self.showAddCustomerPopup = setTimeout(function () {
        //    console.log($(".dx-popup").length);
        //}, 2000);

        self.showAddCustomerPopup = function () {
            self.popupVisible(true);
            if (self.popupInstance) {
                self.popupInstance.show();
            }
        };


        self.addCustomer = function () {
            var customer = {
                name: self.customerName(),
                email: self.customerEmail(),
                address: self.customerAddress(),
                departmentIds: self.selectedDepartments()
            };

            if (!self.editingCustomerId) {
                $.ajax({
                    url: "/api/Customer",
                    type: "POST",
                    contentType: "application/json",
                    data: JSON.stringify(customer),
                    //data: JSON.stringify({
                    //    name: "New Customer",
                    //    email: "new@test.com",
                    //    address: "Delhi"
                    //}),
                    success: function (response) {
                        //self.popupVisible(false);
                        if (self.popupInstance) {
                            self.popupInstance.hide();
                        }
                        console.log("Success", response);
                        apiDataSource.store().clearRawDataCache();
                        apiDataSource.reload();
                        DevExpress.ui.notify(
                            "Customer Added Successfully",
                            "success",
                            2000
                        );
                    }
                });
            }
            else {
                $.ajax({
                    url: "/api/Customer/" + self.editingCustomerId,
                    type: "PUT",
                    contentType: "application/json",
                    data: JSON.stringify(customer),

                    success: function () {

                        self.popupInstance.hide();

                        apiDataSource.reload();

                        self.editingCustomerId = null;
                    }
                });
            }
        };

        self.updateCustomer = function (customer) {
            self.editingCustomerId = customer.id;

            self.customerName(customer.name);
            self.customerEmail(customer.email);
            self.customerAddress(customer.address);
            self.selectedDepartments(customer.departmentIds || []);
            console.log(customer);
            self.popupInstance.show();
        };

            //$.ajax({
            //    url: "/api/Customer/" + customer.id,
            //    type: "PUT",
            //    contentType: "application/json",
            //    //data: JSON.stringify(customer),
            //    data: JSON.stringify(customer),
            //    success: function () {
            //        apiDataSource.reload();
            //    }
            //});
        //};

        self.deleteCustomer = function (id) {
            $.ajax({
                url: "/api/Customer/" + id,
                type: "DELETE",
                success: function () {
                    apiDataSource.reload();
                }
            });
        };
    }


    ko.applyBindings(new MasterViewModel());
});