#include <iostream>
#include <string>
#include <vector>
#include <fstream>
#include "json.hpp" 

using namespace std;
using json = nlohmann::json;

class Person {
protected:
    string cccd;
    string hoTen;
    int namSinh;
public:
    Person(string id, string name, int year) : cccd(id), hoTen(name), namSinh(year) {}
    virtual ~Person() {} 
    
    string getCCCD() const { return cccd; } 
    virtual double tinhPhi() = 0; 
    virtual json toJson() = 0;    
};

class ThuongTru : public Person {
public:
    ThuongTru(string id, string name, int year) : Person(id, name, year) {}
    double tinhPhi() override { return 100000; }
    json toJson() override {
        return json{{"Type", 1}, {"CCCD", cccd}, {"HoTen", hoTen}, {"NamSinh", namSinh}, {"Phi", tinhPhi()}};
    }
};

class TamTru : public Person {
private:
    int thoiHan;
public:
    TamTru(string id, string name, int year, int months) : Person(id, name, year), thoiHan(months) {}
    double tinhPhi() override { return 100000 + (thoiHan * 20000); }
    json toJson() override {
        return json{{"Type", 2}, {"CCCD", cccd}, {"HoTen", hoTen}, {"NamSinh", namSinh}, {"ThoiHan", thoiHan}, {"Phi", tinhPhi()}};
    }
};

void saveDatabase(const vector<Person*>& residents, string filename = "database.json") {
    json j_list = json::array();
    for (auto p : residents) j_list.push_back(p->toJson());
    
    ofstream file(filename);
    if (file.is_open()) {
        file << j_list.dump(4);
        file.close();
    }
}

void loadDatabase(vector<Person*>& residents, string filename = "database.json") {
    ifstream file(filename);
    if (!file.is_open()) return; 
    json j_list;
    try {
        file >> j_list;
        for (auto& item : j_list) {
            int type = item["Type"];
            if (type == 1) residents.push_back(new ThuongTru(item["CCCD"], item["HoTen"], item["NamSinh"]));
            else if (type == 2) residents.push_back(new TamTru(item["CCCD"], item["HoTen"], item["NamSinh"], item["ThoiHan"]));
        }
    } catch (...) {}
    file.close();
}

int main() {
    vector<Person*> residents;
    loadDatabase(residents);
    string input;

    while (getline(cin, input)) {
        if (input == "EXIT") break;

        try {
            json req = json::parse(input);
            string action = req["Action"];

            if (action == "ADD") {
                int type = req["Data"]["Type"];
                string cccd = req["Data"]["CCCD"];
                string hoten = req["Data"]["HoTen"];
                int namsinh = req["Data"]["NamSinh"];

                if (type == 1) residents.push_back(new ThuongTru(cccd, hoten, namsinh));
                else if (type == 2) residents.push_back(new TamTru(cccd, hoten, namsinh, req["Data"]["ThoiHan"]));

                saveDatabase(residents);
                cout << json{{"Status", "Success"}}.dump() << endl;
            }
            else if (action == "REPORT") {
                json res;
                json danhSach = json::array();
                double tongPhi = 0;

                for (auto p : residents) {
                    danhSach.push_back(p->toJson());
                    tongPhi += p->tinhPhi();
                }
                res["Status"] = "Success";
                res["DanhSach"] = danhSach;
                res["TongPhi"] = tongPhi;
                cout << res.dump() << endl;
            }
            else if (action == "DELETE") {
                string target_cccd = req["CCCD"];
                bool found = false;

                for (auto it = residents.begin(); it != residents.end(); ++it) {
                    if ((*it)->getCCCD() == target_cccd) {
                        delete *it;          
                        residents.erase(it); 
                        saveDatabase(residents); 
                        found = true;
                        break; 
                    }
                }

                if (found) cout << json{{"Status", "Success"}}.dump() << endl;
                else cout << json{{"Status", "Error"}, {"Msg", "Không tìm thấy CCCD này trong C++!"}}.dump() << endl;
            }
            else {
                // LƯỚI AN TOÀN: Báo lỗi nếu C# gửi Action tào lao, tránh bị đơ!
                cout << json{{"Status", "Error"}, {"Msg", "C++ không hiểu lệnh Action này!"}}.dump() << endl;
            }
        }
        catch (exception& e) {
            cout << json{{"Status", "Error"}, {"Msg", string("Lỗi nội bộ C++: ") + e.what()}}.dump() << endl;
        }
    }

    for (auto p : residents) delete p;
    residents.clear();
    return 0;
}